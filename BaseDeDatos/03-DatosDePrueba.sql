USE Bridge
GO

EXEC RegistrarUsuario 'Usuario', 'De Prueba', 'prueba@bridge.com', '1234', '2026-11-24'
GO

EXEC RegistrarUsuario 'Laura', 'Fernández', 'prueba2@bridge.com', '1234', '2026-11-24'
GO

DECLARE @IdUsuario INT
SELECT @IdUsuario = IdUsuario FROM Usuarios WHERE Email = 'prueba2@bridge.com'
EXEC CrearGrupo @IdUsuario, 'Rosa', 'Benítez', '1944-03-12', 'Alzheimer leve e hipertensión', 'Hijo/a'
GO

DECLARE @IdUsuario INT
DECLARE @IdGrupo INT
SELECT @IdUsuario = IdUsuario FROM Usuarios WHERE Email = 'prueba2@bridge.com'
SELECT @IdGrupo = IdGrupo FROM Grupos WHERE IdUsuarioResponsable = @IdUsuario
EXEC EnviarMensaje @IdGrupo, @IdUsuario, 'Hola a todos. Armé el grupo para organizarnos con mamá.', '2026-11-28 18:30'
EXEC EnviarMensaje @IdGrupo, @IdUsuario, 'Mañana la llevo al control con la cardióloga.', '2026-11-28 18:32'
GO
