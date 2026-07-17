-- =============================================================
-- EduApoyos - Scripts SQL Requeridos
-- Ejercicio 4.2 - Consultas Avanzadas y Optimización
-- =============================================================

USE EduApoyosDb;
GO

-- -------------------------------------------------------------
-- SCRIPT 1: Índice No Agrupado para optimizar búsquedas
-- (Este índice ya es creado por la migración de EF Core, 
--  pero se documenta aquí con su justificación)
-- -------------------------------------------------------------
-- JUSTIFICACIÓN: El filtrado más frecuente en el panel del Asesor
-- es por Estado y ordenado por FechaSolicitud. Este índice cubre
-- exactamente ese patrón de acceso, evitando un Full Table Scan
-- en tablas con grandes volúmenes de solicitudes.
-- La inclusión de columnas adicionales como MontoSolicitado y
-- TipoApoyo permite que algunas consultas sean cubiertas
-- completamente por el índice (Index Covering).

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_SolicitudesApoyo_Estado_FechaSolicitud'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_SolicitudesApoyo_Estado_FechaSolicitud
    ON dbo.SolicitudesApoyo (Estado, FechaSolicitud DESC)
    INCLUDE (MontoSolicitado, TipoApoyo, EstudianteId, AsesorId);
END
GO

-- -------------------------------------------------------------
-- CONSULTA 1: Total de solicitudes agrupadas por estado
-- Propósito: Dashboard del Asesor – indicadores generales
-- -------------------------------------------------------------
SELECT 
    Estado,
    COUNT(*) AS TotalSolicitudes,
    AVG(MontoSolicitado) AS PromedioMonto,
    SUM(MontoSolicitado) AS MontoTotal,
    MIN(FechaSolicitud) AS PrimeraSolicitud,
    MAX(FechaSolicitud) AS UltimaSolicitud
FROM dbo.SolicitudesApoyo
GROUP BY Estado
ORDER BY TotalSolicitudes DESC;
GO

-- -------------------------------------------------------------
-- CONSULTA 2: Ranking de estudiantes por monto solicitado
-- usando Window Functions (RANK OVER PARTITION)
-- Propósito: Identificar estudiantes con mayor carga de apoyo
-- -------------------------------------------------------------
SELECT 
    u.NombreCompleto AS Estudiante,
    e.NumeroDocumento,
    e.ProgramaAcademico,
    s.TipoApoyo,
    s.Estado,
    s.MontoSolicitado,
    RANK() OVER (
        PARTITION BY s.TipoApoyo 
        ORDER BY s.MontoSolicitado DESC
    ) AS RankingPorTipo,
    SUM(s.MontoSolicitado) OVER (
        PARTITION BY e.Id
    ) AS MontoTotalPorEstudiante
FROM dbo.SolicitudesApoyo s
INNER JOIN dbo.Estudiantes e ON s.EstudianteId = e.Id
INNER JOIN dbo.Usuarios u ON e.UsuarioId = u.Id
WHERE s.Estado != 'Rechazada'
ORDER BY RankingPorTipo, s.TipoApoyo;
GO

-- -------------------------------------------------------------
-- CONSULTA 3: Historial completo de transiciones de estado
-- usando CTE (Common Table Expression) recursiva
-- Propósito: Auditoría del flujo de aprobación de solicitudes
-- -------------------------------------------------------------
WITH HistorialCompleto AS (
    SELECT 
        h.SolicitudId,
        h.EstadoAnterior,
        h.EstadoNuevo,
        h.FechaCambio,
        h.Observacion,
        u.NombreCompleto AS UsuarioResponsable,
        ROW_NUMBER() OVER (
            PARTITION BY h.SolicitudId 
            ORDER BY h.FechaCambio ASC
        ) AS NumeroTransicion,
        DATEDIFF(HOUR, 
            LAG(h.FechaCambio) OVER (PARTITION BY h.SolicitudId ORDER BY h.FechaCambio),
            h.FechaCambio
        ) AS HorasEnEstadoAnterior
    FROM dbo.HistorialEstados h
    INNER JOIN dbo.Usuarios u ON h.UsuarioId = u.Id
),
ResumenSolicitudes AS (
    SELECT 
        s.Id AS SolicitudId,
        u.NombreCompleto AS Estudiante,
        s.TipoApoyo,
        s.MontoSolicitado,
        s.Estado AS EstadoActual,
        s.FechaSolicitud,
        DATEDIFF(DAY, s.FechaSolicitud, s.FechaActualizacion) AS DiasEnProceso
    FROM dbo.SolicitudesApoyo s
    INNER JOIN dbo.Estudiantes e ON s.EstudianteId = e.Id
    INNER JOIN dbo.Usuarios u ON e.UsuarioId = u.Id
)
SELECT 
    rs.Estudiante,
    rs.TipoApoyo,
    rs.MontoSolicitado,
    rs.EstadoActual,
    rs.DiasEnProceso,
    hc.NumeroTransicion,
    hc.EstadoAnterior + ' -> ' + hc.EstadoNuevo AS Transicion,
    hc.UsuarioResponsable,
    hc.HorasEnEstadoAnterior AS HorasDuracionEstadoAnterior,
    hc.Observacion,
    hc.FechaCambio
FROM ResumenSolicitudes rs
INNER JOIN HistorialCompleto hc ON rs.SolicitudId = hc.SolicitudId
ORDER BY rs.Estudiante, hc.FechaCambio;
GO

-- -------------------------------------------------------------
-- CONSULTA 4: Solicitudes aprobadas con tiempo de respuesta
-- y filtrado usando el índice IX_SolicitudesApoyo_Estado_FechaSolicitud
-- Propósito: KPI de eficiencia del proceso de aprobación
-- -------------------------------------------------------------
SELECT TOP 20
    u.NombreCompleto AS Estudiante,
    ua.NombreCompleto AS Asesor,
    s.TipoApoyo,
    s.MontoSolicitado,
    s.FechaSolicitud,
    s.FechaActualizacion,
    DATEDIFF(DAY, s.FechaSolicitud, s.FechaActualizacion) AS DiasHastaResolucion,
    CASE 
        WHEN DATEDIFF(DAY, s.FechaSolicitud, s.FechaActualizacion) <= 3 THEN 'Rápida'
        WHEN DATEDIFF(DAY, s.FechaSolicitud, s.FechaActualizacion) <= 7 THEN 'Normal'
        ELSE 'Demorada'
    END AS CategoriaRespuesta
FROM dbo.SolicitudesApoyo s WITH (INDEX(IX_SolicitudesApoyo_Estado_FechaSolicitud))
INNER JOIN dbo.Estudiantes e ON s.EstudianteId = e.Id
INNER JOIN dbo.Usuarios u ON e.UsuarioId = u.Id
LEFT JOIN dbo.Usuarios ua ON s.AsesorId = ua.Id
WHERE s.Estado IN ('Aprobada', 'Rechazada')
ORDER BY s.FechaSolicitud DESC;
GO

-- -------------------------------------------------------------
-- CONSULTA 5: Reporte mensual de solicitudes por tipo
-- con totales acumulados (ROLLUP)
-- Propósito: Análisis histórico para reportes ejecutivos
-- -------------------------------------------------------------
SELECT 
    ISNULL(CAST(YEAR(FechaSolicitud) AS VARCHAR), 'TOTAL') AS Año,
    ISNULL(CAST(MONTH(FechaSolicitud) AS VARCHAR), 'TOTAL') AS Mes,
    ISNULL(TipoApoyo, 'TODOS') AS TipoApoyo,
    COUNT(*) AS TotalSolicitudes,
    SUM(CASE WHEN Estado = 'Aprobada' THEN 1 ELSE 0 END) AS Aprobadas,
    SUM(CASE WHEN Estado = 'Rechazada' THEN 1 ELSE 0 END) AS Rechazadas,
    SUM(CASE WHEN Estado = 'Pendiente' THEN 1 ELSE 0 END) AS Pendientes,
    SUM(CASE WHEN Estado = 'EnRevision' THEN 1 ELSE 0 END) AS EnRevision,
    SUM(MontoSolicitado) AS MontoTotalSolicitado,
    SUM(CASE WHEN Estado = 'Aprobada' THEN MontoSolicitado ELSE 0 END) AS MontoAprobado,
    ROUND(
        SUM(CASE WHEN Estado = 'Aprobada' THEN 1.0 ELSE 0 END) * 100 / COUNT(*), 2
    ) AS PorcentajeAprobacion
FROM dbo.SolicitudesApoyo
GROUP BY ROLLUP (
    YEAR(FechaSolicitud), 
    MONTH(FechaSolicitud), 
    TipoApoyo
)
ORDER BY Año, Mes, TipoApoyo;
GO
