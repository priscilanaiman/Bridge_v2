-- Exportacion local de la base Bridge.
-- Las contrasenas de Usuarios se reemplazan por 'REDACTED' y deben restablecerse al restaurar.
-- Se omiten sysdiagrams y sus procedimientos auxiliares de diagramas de SQL Server.
-- Los procedimientos se ajustan a la relacion actual entre Miembros.idRol y Roles.id.

IF DB_ID(N'Bridge') IS NULL
    CREATE DATABASE [Bridge];
GO
USE [Bridge]
GO

CREATE TABLE dbo.Usuarios (
    IdUsuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Contrasena VARCHAR(50) NOT NULL,
    FechaRegistro DATETIME NOT NULL
)
GO

CREATE TABLE dbo.AdultosMayores (
    IdAdultoMayor INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    CondicionSalud VARCHAR(500) NULL
)
GO

CREATE TABLE dbo.Roles (
    id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    nombreRol VARCHAR(50) NULL
)
GO

CREATE TABLE dbo.Grupos (
    IdGrupo INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdAdultoMayor INT NOT NULL REFERENCES dbo.AdultosMayores(IdAdultoMayor),
    IdUsuarioResponsable INT NOT NULL REFERENCES dbo.Usuarios(IdUsuario)
)
GO

CREATE TABLE dbo.Miembros (
    IdMiembro INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdGrupo INT NOT NULL REFERENCES dbo.Grupos(IdGrupo),
    IdUsuario INT NOT NULL REFERENCES dbo.Usuarios(IdUsuario),
    idRol INT NOT NULL REFERENCES dbo.Roles(id)
)
GO

CREATE TABLE dbo.Mensajes (
    IdMensaje INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdGrupo INT NOT NULL REFERENCES dbo.Grupos(IdGrupo),
    IdUsuario INT NULL REFERENCES dbo.Usuarios(IdUsuario),
    Texto NVARCHAR(1000) NOT NULL,
    FechaHora DATETIME NOT NULL
)
GO

-- Datos actuales. Se conservan los ID para mantener las relaciones.
SET IDENTITY_INSERT dbo.Roles ON
INSERT INTO dbo.Roles (id, nombreRol) VALUES
    (1, 'Hijo'),
    (2, 'Sobrino'),
    (3, 'Nieto')
SET IDENTITY_INSERT dbo.Roles OFF
GO

SET IDENTITY_INSERT dbo.Usuarios ON
INSERT INTO dbo.Usuarios (IdUsuario, Nombre, Apellido, Email, Contrasena, FechaRegistro) VALUES
    (1, 'Usuario', 'De Prueba', 'prueba@bridge.com', 'REDACTED', '2026-11-24T00:00:00'),
    (2, 'Laura', 'Fernández', 'prueba2@bridge.com', 'REDACTED', '2026-11-24T00:00:00'),
    (3, 'Ezequiel', 'Alfie', 'ezealfie2603@gmail.com', 'REDACTED', '2026-12-02T23:15:54')
SET IDENTITY_INSERT dbo.Usuarios OFF
GO

SET IDENTITY_INSERT dbo.AdultosMayores ON
INSERT INTO dbo.AdultosMayores (IdAdultoMayor, Nombre, Apellido, FechaNacimiento, CondicionSalud) VALUES
    (1, 'Rosa', 'Benítez', '1944-03-12', 'Alzheimer leve e hipertensión')
SET IDENTITY_INSERT dbo.AdultosMayores OFF
GO

SET IDENTITY_INSERT dbo.Grupos ON
INSERT INTO dbo.Grupos (IdGrupo, IdAdultoMayor, IdUsuarioResponsable) VALUES
    (1, 1, 2)
SET IDENTITY_INSERT dbo.Grupos OFF
GO

-- Miembros no tenia filas en la base de origen.

SET IDENTITY_INSERT dbo.Mensajes ON
INSERT INTO dbo.Mensajes (IdMensaje, IdGrupo, IdUsuario, Texto, FechaHora) VALUES
    (1, 1, 2, N'Hola a todos. Armé el grupo para organizarnos con mamá.', '2026-11-28T18:30:00'),
    (2, 1, 2, N'Mañana la llevo al control con la cardióloga.', '2026-11-28T18:32:00')
SET IDENTITY_INSERT dbo.Mensajes OFF
GO
USE Bridge
GO

CREATE PROCEDURE RegistrarUsuario
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @Email VARCHAR(100),
    @Contrasena VARCHAR(50),
    @FechaRegistro DATETIME
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Usuarios WHERE Email = @Email)
    BEGIN
        INSERT INTO Usuarios (Nombre, Apellido, Email, Contrasena, FechaRegistro)
        VALUES (@Nombre, @Apellido, @Email, @Contrasena, @FechaRegistro)
    END
END
GO

CREATE PROCEDURE IniciarSesion
    @Email VARCHAR(100),
    @Contrasena VARCHAR(50)
AS
BEGIN
    SELECT IdUsuario, Nombre, Apellido, Email
    FROM Usuarios
    WHERE Email = @Email AND Contrasena = @Contrasena
END
GO

CREATE PROCEDURE CrearGrupo
    @IdUsuario INT,
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @FechaNacimiento DATE,
    @CondicionSalud VARCHAR(500),
    @Rol VARCHAR(20)
AS
BEGIN
    DECLARE @IdAdultoMayor INT
    DECLARE @IdGrupo INT

    INSERT INTO AdultosMayores (Nombre, Apellido, FechaNacimiento, CondicionSalud)
    VALUES (@Nombre, @Apellido, @FechaNacimiento, @CondicionSalud)

    SELECT @IdAdultoMayor = MAX(IdAdultoMayor) FROM AdultosMayores

    INSERT INTO Grupos (IdAdultoMayor, IdUsuarioResponsable)
    VALUES (@IdAdultoMayor, @IdUsuario)

    SELECT @IdGrupo = MAX(IdGrupo) FROM Grupos

    INSERT INTO Miembros (IdGrupo, IdUsuario, idRol)
    VALUES (@IdGrupo, @IdUsuario, (SELECT id FROM dbo.Roles WHERE nombreRol = @Rol))

    SELECT @IdGrupo
END
GO

CREATE PROCEDURE ObtenerMisGrupos
    @IdUsuario INT
AS
BEGIN
    SELECT Grupos.IdGrupo, AdultosMayores.Nombre, AdultosMayores.Apellido, AdultosMayores.FechaNacimiento
    FROM Miembros
    INNER JOIN Grupos ON Miembros.IdGrupo = Grupos.IdGrupo
    INNER JOIN AdultosMayores ON Grupos.IdAdultoMayor = AdultosMayores.IdAdultoMayor
    WHERE Miembros.IdUsuario = @IdUsuario
    ORDER BY AdultosMayores.Nombre
END
GO

CREATE PROCEDURE ObtenerGrupo
    @IdGrupo INT,
    @IdUsuario INT
AS
BEGIN
    SELECT Grupos.IdGrupo, Grupos.IdUsuarioResponsable, AdultosMayores.Nombre, AdultosMayores.Apellido, AdultosMayores.FechaNacimiento, AdultosMayores.CondicionSalud
    FROM Miembros
    INNER JOIN Grupos ON Miembros.IdGrupo = Grupos.IdGrupo
    INNER JOIN AdultosMayores ON Grupos.IdAdultoMayor = AdultosMayores.IdAdultoMayor
    WHERE Miembros.IdUsuario = @IdUsuario AND Grupos.IdGrupo = @IdGrupo
END
GO

CREATE PROCEDURE ObtenerResponsableDelGrupo
    @IdGrupo INT
AS
BEGIN
    SELECT Usuarios.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, (SELECT Roles.nombreRol FROM dbo.Roles AS Roles WHERE Roles.id = Miembros.idRol) AS Rol
    FROM Miembros
    INNER JOIN Usuarios ON Miembros.IdUsuario = Usuarios.IdUsuario
    INNER JOIN Grupos ON Miembros.IdGrupo = Grupos.IdGrupo
    WHERE Miembros.IdGrupo = @IdGrupo AND Miembros.IdUsuario = Grupos.IdUsuarioResponsable
END
GO

CREATE PROCEDURE ObtenerMiembro
    @IdGrupo INT,
    @IdUsuario INT
AS
BEGIN
    SELECT Usuarios.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, (SELECT Roles.nombreRol FROM dbo.Roles AS Roles WHERE Roles.id = Miembros.idRol) AS Rol
    FROM Miembros
    INNER JOIN Usuarios ON Miembros.IdUsuario = Usuarios.IdUsuario
    WHERE Miembros.IdGrupo = @IdGrupo AND Miembros.IdUsuario = @IdUsuario
END
GO

CREATE PROCEDURE ObtenerOtrosMiembrosDelGrupo
    @IdGrupo INT,
    @IdUsuario INT
AS
BEGIN
    SELECT Usuarios.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, (SELECT Roles.nombreRol FROM dbo.Roles AS Roles WHERE Roles.id = Miembros.idRol) AS Rol
    FROM Miembros
    INNER JOIN Usuarios ON Miembros.IdUsuario = Usuarios.IdUsuario
    INNER JOIN Grupos ON Miembros.IdGrupo = Grupos.IdGrupo
    WHERE Miembros.IdGrupo = @IdGrupo AND Miembros.IdUsuario <> Grupos.IdUsuarioResponsable AND Miembros.IdUsuario <> @IdUsuario
    ORDER BY Usuarios.Nombre
END
GO

CREATE PROCEDURE ObtenerUsuarioPorEmail
    @Email VARCHAR(100)
AS
BEGIN
    SELECT IdUsuario, Nombre, Apellido, Email
    FROM Usuarios
    WHERE Email = @Email
END
GO

CREATE PROCEDURE AgregarMiembroAlGrupo
    @IdGrupo INT,
    @IdUsuario INT,
    @Rol VARCHAR(20)
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Miembros WHERE IdGrupo = @IdGrupo AND IdUsuario = @IdUsuario)
    BEGIN
        INSERT INTO Miembros (IdGrupo, IdUsuario, idRol)
        VALUES (@IdGrupo, @IdUsuario, (SELECT id FROM dbo.Roles WHERE nombreRol = @Rol))
    END
END
GO

CREATE PROCEDURE CambiarRolDelMiembro
    @IdGrupo INT,
    @IdUsuario INT,
    @Rol VARCHAR(20)
AS
BEGIN
    UPDATE Miembros SET idRol = (SELECT id FROM dbo.Roles WHERE nombreRol = @Rol)
    WHERE IdGrupo = @IdGrupo AND IdUsuario = @IdUsuario
END
GO

CREATE PROCEDURE QuitarMiembroDelGrupo
    @IdGrupo INT,
    @IdUsuario INT
AS
BEGIN
    IF NOT EXISTS (SELECT * FROM Grupos WHERE IdGrupo = @IdGrupo AND IdUsuarioResponsable = @IdUsuario)
    BEGIN
        DELETE FROM Miembros
        WHERE IdGrupo = @IdGrupo AND IdUsuario = @IdUsuario
    END
END
GO

CREATE PROCEDURE EditarGrupo
    @IdGrupo INT,
    @IdUsuario INT,
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @FechaNacimiento DATE,
    @CondicionSalud VARCHAR(500)
AS
BEGIN
    DECLARE @IdAdultoMayor INT

    SELECT @IdAdultoMayor = IdAdultoMayor
    FROM Grupos
    WHERE IdGrupo = @IdGrupo AND IdUsuarioResponsable = @IdUsuario

    UPDATE AdultosMayores
    SET Nombre = @Nombre, Apellido = @Apellido, FechaNacimiento = @FechaNacimiento, CondicionSalud = @CondicionSalud
    WHERE IdAdultoMayor = @IdAdultoMayor
END
GO

CREATE PROCEDURE TransferirResponsable
    @IdGrupo INT,
    @IdUsuario INT,
    @IdUsuarioNuevoResponsable INT
AS
BEGIN
    IF EXISTS (SELECT * FROM Miembros WHERE IdGrupo = @IdGrupo AND IdUsuario = @IdUsuarioNuevoResponsable)
    BEGIN
        UPDATE Grupos SET IdUsuarioResponsable = @IdUsuarioNuevoResponsable
        WHERE IdGrupo = @IdGrupo AND IdUsuarioResponsable = @IdUsuario
    END
END
GO

CREATE PROCEDURE EliminarGrupo
    @IdGrupo INT,
    @IdUsuario INT
AS
BEGIN
    IF EXISTS (SELECT * FROM Grupos WHERE IdGrupo = @IdGrupo AND IdUsuarioResponsable = @IdUsuario)
    BEGIN
        DECLARE @IdAdultoMayor INT

        SELECT @IdAdultoMayor = IdAdultoMayor FROM Grupos WHERE IdGrupo = @IdGrupo

        DELETE FROM Mensajes WHERE IdGrupo = @IdGrupo
        DELETE FROM Miembros WHERE IdGrupo = @IdGrupo
        DELETE FROM Grupos WHERE IdGrupo = @IdGrupo
        DELETE FROM AdultosMayores WHERE IdAdultoMayor = @IdAdultoMayor
    END
END
GO

CREATE PROCEDURE ObtenerUsuario
    @IdUsuario INT
AS
BEGIN
    SELECT IdUsuario, Nombre, Apellido, Email
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario
END
GO

CREATE PROCEDURE EditarMisDatos
    @IdUsuario INT,
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50)
AS
BEGIN
    UPDATE Usuarios SET Nombre = @Nombre, Apellido = @Apellido
    WHERE IdUsuario = @IdUsuario
END
GO

CREATE PROCEDURE CambiarContrasena
    @IdUsuario INT,
    @ContrasenaActual VARCHAR(50),
    @ContrasenaNueva VARCHAR(50)
AS
BEGIN
    UPDATE Usuarios SET Contrasena = @ContrasenaNueva
    WHERE IdUsuario = @IdUsuario AND Contrasena = @ContrasenaActual
END
GO

CREATE PROCEDURE ObtenerMensajesDelGrupo
    @IdGrupo INT
AS
BEGIN
    SELECT Mensajes.IdMensaje, Mensajes.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, (SELECT Roles.nombreRol FROM dbo.Roles AS Roles WHERE Roles.id = Miembros.idRol) AS Rol, Mensajes.Texto, Mensajes.FechaHora
    FROM Mensajes
    LEFT JOIN Usuarios ON Mensajes.IdUsuario = Usuarios.IdUsuario
    LEFT JOIN Miembros ON Mensajes.IdGrupo = Miembros.IdGrupo AND Mensajes.IdUsuario = Miembros.IdUsuario
    WHERE Mensajes.IdGrupo = @IdGrupo
    ORDER BY Mensajes.FechaHora, Mensajes.IdMensaje
END
GO

CREATE PROCEDURE EnviarMensaje
    @IdGrupo INT,
    @IdUsuario INT,
    @Texto NVARCHAR(1000),
    @FechaHora DATETIME
AS
BEGIN
    IF EXISTS (SELECT * FROM Miembros WHERE IdGrupo = @IdGrupo AND IdUsuario = @IdUsuario)
    BEGIN
        INSERT INTO Mensajes (IdGrupo, IdUsuario, Texto, FechaHora)
        VALUES (@IdGrupo, @IdUsuario, @Texto, @FechaHora)
    END
END
GO

CREATE PROCEDURE EnviarMensajeDeSistema
    @IdGrupo INT,
    @Texto NVARCHAR(1000),
    @FechaHora DATETIME
AS
BEGIN
    INSERT INTO Mensajes (IdGrupo, IdUsuario, Texto, FechaHora)
    VALUES (@IdGrupo, NULL, @Texto, @FechaHora)
END
GO

CREATE PROCEDURE ObtenerRoles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT nombreRol FROM dbo.Roles;
END
GO