-- Conexion para el codigo
-- Portatil: Server=localhost\SQLEXPRESS;Database=Hotel;Trusted_Connection=True;TrustServerCertificate=True;

create database Hotel;

-- Drop Tables
drop table bookings;
drop table rooms;
drop table clients;
drop table categories;
drop table beds;

use Hotel;
go

-- Tabla clientes
create table clients
(
	client_id int identity primary key,
	client_name varchar(50),
	client_surname varchar(50),
	client_email varchar(50)
);

-- Tabla para las camas
create table beds
(
	bed_id int identity primary key,
	bed_name varchar(30)
);

-- Tabla para las categorias de las habitaciones
create table categories
(
	cat_id int identity primary key,
	cat_name varchar(50)
);


-- Tabla para las habitacioens
create table rooms
(
	room_id int identity primary key,
	room_cat int,
	room_bed int,
	room_floor int,
	room_number int,
	room_price float,
	room_isAvaible bit,

	foreign key(room_cat) references categories(cat_id) on delete cascade,
	foreign key(room_bed) references beds(bed_id) on delete cascade
);

-- Tabla para las reservas

create table bookings
(
	book_id int identity primary key,
	book_client int,
	book_room int,
	book_people int,
	book_start_date date,
	book_end_date date,

	foreign key(book_client) references clients(client_id) on delete cascade,
	foreign key(book_room) references rooms(room_id) on delete cascade
);

-- Insertamos datos de ejemplos

-- Insertar clientes
INSERT INTO Clients (client_name, client_surname, client_email) VALUES
('Juan', 'Pérez', 'juan.perez@email.com'),
('Ana', 'Gómez', 'ana.gomez@email.com'),
('Carlos', 'López', 'carlos.lopez@email.com'),
('María', 'Fernández', 'maria.fernandez@email.com'),
('Luis', 'Martínez', 'luis.martinez@email.com'),
('Sofía', 'Torres', 'sofia.torres@email.com'),
('Pedro', 'Ramírez', 'pedro.ramirez@email.com'),
('Laura', 'Hernández', 'laura.hernandez@email.com'),
('Diego', 'Sánchez', 'diego.sanchez@email.com'),
('Carmen', 'Díaz', 'carmen.diaz@email.com');

-- Insertar camas
INSERT INTO beds (bed_name) VALUES
('Individual'),
('Doble'),
('Queen'),
('King'),
('Litera'),
('Sofá cama'),
('Matrimonial'),
('Futón'),
('Cuna'),
('Extra grande');

-- Insertar categorías de habitaciones
INSERT INTO categories (cat_name) VALUES
('Económica'),
('Estándar'),
('Deluxe'),
('Suite Junior'),
('Suite Ejecutiva'),
('Penthouse'),
('Doble'),
('Triple'),
('Familiar'),
('Presidencial');

-- Insertar habitaciones (usando IDs de categorías y camas según orden)
INSERT INTO rooms (room_cat, room_bed, room_floor, room_number, room_price, room_isAvaible) VALUES
(1, 1, 1, 101, 50.0, 1),
(2, 2, 1, 102, 75.0, 1),
(3, 3, 2, 201, 120.0, 1),
(4, 4, 2, 202, 180.0, 1),
(5, 5, 3, 301, 250.0, 1),
(6, 6, 3, 302, 400.0, 1),
(7, 7, 4, 401, 90.0, 1),
(8, 8, 4, 402, 130.0, 1),
(9, 9, 5, 501, 200.0, 1),
(10, 10, 5, 502, 500.0, 1);

-- Insertar reservas (IDs de clientes y habitaciones según orden)
INSERT INTO bookings (book_client, book_room, book_people, book_start_date, book_end_date)
VALUES
    (1, 1, 2, '2024-02-20', '2024-02-25'),
    (2, 2, 1, '2024-03-05', '2024-03-10'),
    (3, 3, 3, '2024-04-15', '2024-04-20'),
    (4, 4, 2, '2024-05-01', '2024-05-07'),
    (5, 5, 4, '2024-06-10', '2024-06-15'),
    (6, 6, 1, '2024-07-05', '2024-07-12'),
    (7, 7, 2, '2024-08-20', '2024-08-25'),
    (8, 8, 3, '2024-09-10', '2024-09-17'),
    (9, 9, 2, '2024-10-01', '2024-10-05'),
    (10, 10, 1, '2024-11-15', '2024-11-20');



