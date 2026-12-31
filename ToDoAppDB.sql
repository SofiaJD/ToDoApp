
CREATE DATABASE ToDoAppDB;
GO

USE ToDoAppDB;
GO

CREATE TABLE Tareas
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETDATE(),
    FechaVencimiento DATE NULL,
    Completada BIT NOT NULL DEFAULT 0
);
GO

-- Datos iniciales de prueba
INSERT INTO Tareas
    (Titulo, Descripcion, FechaVencimiento, Completada)
VALUES
    ('Estudiar .NET MAUI', 'Aprender a consumir una API REST', '2026-12-30', 0),
    ('Realizar actividad', 'Desarrollar una aplicación móvil', '2026-12-28', 0),
    ('Practicar C#', 'Repasar programación orientada a objetos', NULL, 1);
GO

SELECT * FROM Tareas;
GO
