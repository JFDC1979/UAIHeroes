--creo bbdd --

CREATE DATABASE UAIHeroesDB;
GO

-- uso esta bbdd miestras estoy en master namespace --
USE UAIHeroesDB;
GO

-- cro tablas --
CREATE TABLE Clase
(
    ID_CLASE INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DESCRIPCION VARCHAR(50) NOT NULL
);
GO

CREATE TABLE Personaje
(
    ID_PERSONAJE INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ID_CLASE INT NOT NULL,
    NOMBRE VARCHAR(100) NOT NULL,
    NIVEL INT NOT NULL,
    PUNTOS_VIDA INT NOT NULL,
    FUERZA INT NOT NULL,
    AGILIDAD INT NOT NULL,
    FECHA_CREACION DATETIME NOT NULL,

-- genero la foreing key y la primary --
    CONSTRAINT FK_Personaje_Clase
    FOREIGN KEY (ID_CLASE) REFERENCES Clase(ID_CLASE)
);
GO


-- inserto datos en clase --
INSERT INTO Clase (DESCRIPCION)
VALUES 
('Guerrero'),
('Mago'),
('Arquero');
GO

-- inserto datos en personaje
INSERT INTO Personaje 
(ID_CLASE, NOMBRE, NIVEL, PUNTOS_VIDA, FUERZA, AGILIDAD, FECHA_CREACION)
VALUES
(1, 'Thor', 5, 150, 20, 12, GETDATE()),
(2, 'Merlin', 10, 120, 8, 30, GETDATE()),
(3, 'Legolas', 7, 130, 15, 35, GETDATE());
GO

