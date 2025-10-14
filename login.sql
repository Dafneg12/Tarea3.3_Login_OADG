create database login;
use login;

create table usuarios (
	usuarioId int primary key auto_increment,
    nombre varchar(50) not null,
    apellidoPaterno varchar(20) not null,
    apellidoMaterno varchar(20) not null,
    telefono char(10) not null,
    correo varchar(50) not null,
    fechaNac date not null,
    usuario varchar(20) unique not null,
    password varchar(40) not null
);

insert into usuarios (nombre, apellidoPaterno, apellidoMaterno, telefono, correo, fechaNac, usuario, password) 
values('Dafne Guadalupe', 'Orozco', 'Aguirre', '4451401257', 'dafne@gmail.com', '2005-12-12', 'admin', sha1('daf'));

select * from usuarios;




