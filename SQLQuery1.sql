CREATE TABLE Categorias (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255),
    FechaRegistro DATE,
    Borrado BIT
);


CREATE TABLE Empresas_Instaladoras (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL,
    Razon_Social NVARCHAR(150),
    Telefono NVARCHAR(20),
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Borrado BIT 
);


CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL,
    Apellido NVARCHAR(150) NOT NULL,
    Carnet NVARCHAR(50) NOT NULL,
    Rol NVARCHAR(50) NOT NULL,
    Correo NVARCHAR(150) UNIQUE NOT NULL,
    Clave NVARCHAR(255) NOT NULL,
    FechaRegistro DATE,
    Borrado BIT 
);

 


CREATE TABLE Tecnicos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20),
    Especialidad NVARCHAR(100),
    FechaRegistro DATE,
    Borrado BIT
);

CREATE TABLE Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombres NVARCHAR(150) NOT NULL,
    Apellidos NVARCHAR(150) NOT NULL,
    Ci NVARCHAR(20),
    Barrio NVARCHAR(100),
    CodigoPlus NVARCHAR(50),
    Direccion NVARCHAR(200),
    Piso NVARCHAR(20),
    Razon_Social NVARCHAR(150),
    FechaRegistro DATE,
    Borrado BIT
);

 
CREATE TABLE Instalaciones (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Numero_Instalacion NVARCHAR(50) NOT NULL,

    Fecha_Ingreso DATETIME,
    Estado NVARCHAR(50),
    FechaRegistro DATE,
    Borrado BIT,

    Id_Cliente INT NOT NULL,
    Id_Categorias INT NOT NULL,
    Id_Empresas INT NOT NULL,
    Id_Usuarios INT NOT NULL,

    CONSTRAINT FK_Instalacion_Cliente
        FOREIGN KEY (Id_Cliente) REFERENCES Clientes(Id),

    CONSTRAINT FK_Instalacion_Categorias 
        FOREIGN KEY (Id_Categorias) REFERENCES Categorias(Id),

    CONSTRAINT FK_Instalaciones_Empresas
        FOREIGN KEY (Id_Empresas) REFERENCES Empresas_Instaladoras(Id),

    CONSTRAINT FK_Instalaciones_Usuarios
        FOREIGN KEY (Id_Usuarios) REFERENCES Usuarios(Id)
);

CREATE TABLE Acometidas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha_Solicitud DATETIME,
    Fecha_Ejecucion DATETIME,
    Subir_Archivo NVARCHAR(255),
    Imprimir BIT DEFAULT 0,
    FechaRegistro DATE,
    Borrado BIT,

    Id_Instalaciones INT NOT NULL,

    CONSTRAINT FK_Acometidas_Instalaciones
        FOREIGN KEY (Id_Instalaciones) REFERENCES Instalaciones(Id)
);



CREATE TABLE CheckLists (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Confirmacion BIT NOT NULL,
    Observacion NVARCHAR(255),
    FechaRegistro DATE,
    Borrado BIT ,

    Id_Instalaciones INT NOT NULL,
    Id_Usuarios INT NOT NULL,

    CONSTRAINT FK_CheckLists_Instalaciones
        FOREIGN KEY (Id_Instalaciones) REFERENCES Instalaciones(Id),

    CONSTRAINT FK_CheckLists_Usuarios
        FOREIGN KEY (Id_Usuarios) REFERENCES Usuarios(Id)
);


CREATE TABLE Instalaciones_Tecnicos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tipo_Tecnico NVARCHAR(100),
    FechaRegistro Date,
    Borrado BIT, 

    Id_Instalaciones INT NOT NULL,
    Id_Tecnicos INT NOT NULL,


    CONSTRAINT FK_IT_Instalaciones
        FOREIGN KEY (Id_Instalaciones) REFERENCES Instalaciones(Id),

    CONSTRAINT FK_IT_Tecnicos
        FOREIGN KEY (Id_Tecnicos) REFERENCES Tecnicos(Id)
);