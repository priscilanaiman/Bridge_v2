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

    INSERT INTO Miembros (IdGrupo, IdUsuario, Rol)
    VALUES (@IdGrupo, @IdUsuario, @Rol)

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
    SELECT Usuarios.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, Miembros.Rol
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
    SELECT Usuarios.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, Miembros.Rol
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
    SELECT Usuarios.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, Miembros.Rol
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
        INSERT INTO Miembros (IdGrupo, IdUsuario, Rol)
        VALUES (@IdGrupo, @IdUsuario, @Rol)
    END
END
GO

CREATE PROCEDURE CambiarRolDelMiembro
    @IdGrupo INT,
    @IdUsuario INT,
    @Rol VARCHAR(20)
AS
BEGIN
    UPDATE Miembros SET Rol = @Rol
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
    SELECT Mensajes.IdMensaje, Mensajes.IdUsuario, Usuarios.Nombre, Usuarios.Apellido, Miembros.Rol, Mensajes.Texto, Mensajes.FechaHora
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
