CREATE DATABASE LosPatitosDB;
GO

USE LosPatitosDB;
GO

CREATE TABLE Comercios (
	IDComercio INT IDENTITY(1,1) PRIMARY KEY,
	Identificacion VARCHAR(30) NOT NULL,
	TipoIdentificacion INT NOT NULL,
	Nombre VARCHAR(200) NOT NULL,
	TipoComercio INT NOT NULL,
	Telefono VARCHAR(20) NOT NULL,
	Correo VARCHAR(200) NOT NULL,
	Direccion VARCHAR(500) NOT NULL,
	Registro DATETIME NOT NULL DEFAULT GETDATE(),
	Modificacion DATETIME NULL,
	Estado INT NOT NULL DEFAULT 1
);
GO

DROP TABLE Comercios;
GO

ALTER TABLE Cajas DROP CONSTRAINT FK_Caja_Comercio;
DROP TABLE Comercios;


ALTER TABLE Comercios
ADD CONSTRAINT UQ_Comercios_Identificacion UNIQUE (Identificacion);

ALTER TABLE Comercios
ALTER COLUMN Estado INT NOT NULL;

CREATE TABLE Cajas (
	IDCaja INT IDENTITY(1,1) PRIMARY KEY,
	IDComercio INT NOT NULL,
	Nombre VARCHAR(100) NOT NULL,
	Descripcion VARCHAR(150) NOT NULL,
	TelefonoSINPE VARCHAR(10) NOT NULL,
	Registro DATETIME NOT NULL DEFAULT GETDATE(),
	Modificacion DATETIME NULL,
	Estadp BIT NOT NULL DEFAULT 1,
	CONSTRAINT FK_Caja_Comercio FOREIGN KEY(IDComercio) REFERENCES Comercios(IDComercio),
	CONSTRAINT UQ_Caja_Nombre UNIQUE(Nombre)
);

CREATE TABLE Sinpes (
	ID INT IDENTITY(1,1) PRIMARY KEY,
	TelefonoOrigen VARCHAR(10) NOT NULL,
	NombreOrigen VARCHAR(200) NOT NULL,
	TelefonoDestinatario VARCHAR(10) NOT NULL,
	NombreDestinatario VARCHAR(200) NOT NULL,
	Monto DECIMAL(18,2) NOT NULL,
	Descripcion VARCHAR(50) NULL,
	Registro DATETIME NOT NULL DEFAULT GETDATE(),
	Estado BIT NOT NULL DEFAULT 0,
	IDCaja INT NOT NULL,
	FOREIGN KEY (IDCaja) REFERENCES Cajas(IDCaja)
);

CREATE TABLE BitacoraEventos (
	ID INT IDENTITY(1,1) PRIMARY KEY,
	TablaEvento VARCHAR(20) NOT NULL,
	TipoEvento VARCHAR(20) NOT NULL,
	FechaEvento DATETIME NOT NULL DEFAULT GETDATE(),
	DescripcionEvento VARCHAR(MAX) NOT NULL,
	StackTrace VARCHAR(MAX) NULL,
	DatosAnteriores VARCHAR(MAX) NULL,
	DatosPosteriores VARCHAR(MAX) NULL
);


ALTER TABLE Comercios
ALTER COLUMN Estado INT NOT NULL;

SELECT name 
FROM sys.default_constraints 
WHERE parent_object_id = OBJECT_ID('Comercios')
AND parent_column_id = (
    SELECT column_id 
    FROM sys.columns 
    WHERE object_id = OBJECT_ID('Comercios')
    AND name = 'Estado'
);

CREATE TABLE ReportesMensuales (
    IDReporte INT IDENTITY(1,1) PRIMARY KEY,
    IDComercio INT NOT NULL,
    CantidadCajas INT NOT NULL,
    TotalRecaudado DECIMAL(18,2) NOT NULL,
    CantidadSINPES INT NOT NULL,
    TotalComision DECIMAL(18,2) NOT NULL,
    FechaReporte DATETIME NOT NULL DEFAULT GETDATE(),
	MesReporte INT NOT NULL,
	AñoReporte INT NOT NULL

    CONSTRAINT FK_Reportes_Comercio 
        FOREIGN KEY (IDComercio) REFERENCES Comercios(IDComercio),

    CONSTRAINT UQ_Reportes_Comercio_Mes 
        UNIQUE (IDComercio, MesReporte, AñoReporte)
);

CREATE TABLE ConfiguracionComercios(
	IDConfiguracion INT IDENTITY(1,1) PRIMARY KEY,
	IDComercio INT NOT NULL UNIQUE,
	TipoConfiguracion INT NOT NULL,
	Comision DECIMAL(5,2) NOT NULL,
	Registro DATETIME NOT NULL DEFAULT GETDATE(),
	Modificacion DATETIME NULL,
	EstadoConfiguracion INT NOT NULL DEFAULT 1,

	CONSTRAINT FK_ConfiguracionComercio_Comercio
		FOREIGN KEY (IDComercio) REFERENCES Comercios(IDComercio)
);

DROP TABLE ConfiguracionComercios;

ALTER TABLE Comercios
DROP CONSTRAINT DF__Comercios__Estad__4AB81AF0;

ALTER TABLE Comercios
ADD CONSTRAINT DF_Comercios_Estado DEFAULT 1 FOR Estado;

EXEC sp_rename 'Cajas.Estadp', 'Estado', 'COLUMN';

ALTER TABLE Sinpes
ADD IDComercio INT NOT NULL DEFAULT 1;

ALTER TABLE Sinpes
ALTER COLUMN TelefonoDestinatario VARCHAR(10) NOT NULL;

CREATE TABLE Usuarios(
	IDUsuario INT IDENTITY(1,1) PRIMARY KEY,
	IDComercio INT NOT NULL,
	IDNetUser UNIQUEIDENTIFIER NULL,
	Nombres VARCHAR(100) NOT NULL,
	PrimerApellido VARCHAR(100) NOT NULL,
	SegundoApellido VARCHAR(100) NOT NULL,
	Identificacion VARCHAR(10) NOT NULL,
	Correo VARCHAR(200) NOT NULL,

	Registro DATETIME NOT NULL DEFAULT GETDATE(),
	Modificacion DATETIME NULL,

	Estado BIT NOT NULL DEFAULT 1,

	CONSTRAINT FK_Usuarios_Comercio
		FOREIGN KEY (IDComercio) REFERENCES Comercios(IDComercio),
	CONSTRAINT UQ_Usuarios_Identificacion
		UNIQUE (Identificacion)
);
GO

DROP DATABASE LosPatitosDB;
GO
SELECT * FROM AspNetUsers
GO
SELECT * FROM AspNetRoles;

INSERT INTO Usuarios
(
    IDComercio,
    Nombres,
    PrimerApellido,
    SegundoApellido,
    Identificacion,
	Estado,
    Correo
)
VALUES
(
    1,
    'Alonso',
    'Perez',
    'Gomez',
    '123456789',
	'True',
    'alonso@gmail.com'
);

S