-- Script para una base nueva o vacía. Incluye los datos iniciales.
IF DB_ID(N'ReclamosDB') IS NULL EXEC(N'CREATE DATABASE [ReclamosDB]');
GO
USE [ReclamosDB];
GO
CREATE TABLE [CategoriasReclamos] (
    [CategoriaID] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Descripcion] nvarchar(100) NOT NULL,
    [Estado] bit NOT NULL,
    CONSTRAINT [PK_CategoriasReclamos] PRIMARY KEY ([CategoriaID])
);
GO


CREATE TABLE [EstadosReclamos] (
    [EstadoID] int NOT NULL IDENTITY,
    [Descripcion] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_EstadosReclamos] PRIMARY KEY ([EstadoID])
);
GO


CREATE TABLE [Reclamos] (
    [ReclamoID] int NOT NULL IDENTITY,
    [NumeroReclamo] nvarchar(30) NOT NULL,
    [NombreSolicitante] nvarchar(150) NOT NULL,
    [Documento] nvarchar(30) NOT NULL,
    [Asunto] nvarchar(150) NOT NULL,
    [CategoriaID] int NOT NULL,
    [Descripcion] nvarchar(max) NOT NULL,
    [EstadoID] int NOT NULL,
    [FechaRegistro] datetime NOT NULL,
    CONSTRAINT [PK_Reclamos] PRIMARY KEY ([ReclamoID]),
    CONSTRAINT [UQ_Reclamos_NumeroReclamo] UNIQUE ([NumeroReclamo]),
    CONSTRAINT [FK_Reclamos_CategoriasReclamos_CategoriaID] FOREIGN KEY ([CategoriaID]) REFERENCES [CategoriasReclamos] ([CategoriaID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Reclamos_EstadosReclamos_EstadoID] FOREIGN KEY ([EstadoID]) REFERENCES [EstadosReclamos] ([EstadoID]) ON DELETE NO ACTION
);
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoriaID', N'Descripcion', N'Estado', N'Nombre') AND [object_id] = OBJECT_ID(N'[CategoriasReclamos]'))
    SET IDENTITY_INSERT [CategoriasReclamos] ON;
INSERT INTO [CategoriasReclamos] ([CategoriaID], [Descripcion], [Estado], [Nombre])
VALUES (1, N'Acceso y funcionamiento de plataformas', CAST(1 AS bit), N'Servicios digitales'),
(2, N'Consultas sobre la atención recibida', CAST(1 AS bit), N'Atención al usuario'),
(3, N'Incidentes con equipos e instalaciones', CAST(1 AS bit), N'Equipamiento'),
(4, N'Categoría inactiva conservada para consultas', CAST(0 AS bit), N'Servicios discontinuados');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoriaID', N'Descripcion', N'Estado', N'Nombre') AND [object_id] = OBJECT_ID(N'[CategoriasReclamos]'))
    SET IDENTITY_INSERT [CategoriasReclamos] OFF;
GO


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EstadoID', N'Descripcion') AND [object_id] = OBJECT_ID(N'[EstadosReclamos]'))
    SET IDENTITY_INSERT [EstadosReclamos] ON;
INSERT INTO [EstadosReclamos] ([EstadoID], [Descripcion])
VALUES (1, N'Pendiente'),
(2, N'En proceso'),
(3, N'Resuelto'),
(4, N'Cerrado');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EstadoID', N'Descripcion') AND [object_id] = OBJECT_ID(N'[EstadosReclamos]'))
    SET IDENTITY_INSERT [EstadosReclamos] OFF;
GO


CREATE UNIQUE INDEX [IX_EstadosReclamos_Descripcion] ON [EstadosReclamos] ([Descripcion]);
GO


CREATE INDEX [IX_Reclamos_CategoriaID] ON [Reclamos] ([CategoriaID]);
GO


CREATE INDEX [IX_Reclamos_EstadoID] ON [Reclamos] ([EstadoID]);
GO


