CREATE DATABASE DBCRUDCORE;

USE DBCRUDCORE;

create table CARGO(
IdCargo int primary key identity(1,1),
Descripcion varchar(50)
)

create table EMPLEADO(
IdEmpleado int primary key identity(1,1),
NombreCompleto varchar(60),
Correo varchar(60),
Telefono varchar(60),
IdCargo int,
CONSTRAINT FK_Cargo FOREIGN KEY (IdCargo) REFERENCES CARGO(IdCargo)
)

INSERT INTO CARGO(Descripcion) VALUES
('Asistente de ventas'),
('Diseñador de marketing'),
('Atención al cliente')

SELECT * FROM CARGO;

INSERT INTO EMPLEADO(NombreCompleto,Correo,Telefono,IdCargo) VALUES
('Jose Perez','jose@gmail.com','28982332', 1)

SELECT * FROM EMPLEADO;