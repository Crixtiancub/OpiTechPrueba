using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace EduApoyos.Tests.Integration.Controllers;

public class AuthControllerTests : IClassFixture<EduApoyosWebFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(EduApoyosWebFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var loginRequest = new { Email = "notexists@test.com", Password = "WrongPassword" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithEmptyEmail_ReturnsBadRequest()
    {
        // Arrange
        var loginRequest = new { Email = "", Password = "SomePassword123" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsOk()
    {
        // Arrange
        var registerRequest = new
        {
            NombreCompleto = "Test User Integration",
            Email = "integration_test@test.com",
            Password = "Password123!",
            Rol = 0 // Asesor
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Register_StudentWithProfile_ReturnsOk()
    {
        // Arrange
        var registerRequest = new
        {
            NombreCompleto = "Estudiante Integration",
            Email = "integration_student@test.com",
            Password = "Password123!",
            Rol = 1, // Estudiante
            NumeroDocumento = "987654321",
            TipoDocumento = 1, // CC
            ProgramaAcademico = "Ingeniería de Software",
            Semestre = 3
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetSolicitudes_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/solicitudes");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetEstudiantes_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/estudiantes");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetMySolicitudes_AsAuthenticatedStudent_ReturnsOkWithSolicitudes()
    {
        // Arrange
        var loginRequest = new { Email = "estudiante@eduapoyos.com", Password = "Password123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        loginResponse.EnsureSuccessStatusCode();
        var tokenContent = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var accessToken = tokenContent.GetProperty("token").GetString();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        // Act
        var response = await _client.GetAsync("/api/estudiantes/me/solicitudes");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var solicitudes = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(solicitudes.ValueKind == JsonValueKind.Array);
    }
}
