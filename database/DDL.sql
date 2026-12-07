create database databaseRiscoERabisco;
use databaseRiscoERabisco;

create table Usuario(
Id_Usuario int primary key auto_increment,
Nome varchar(100) not null,
Email varchar(100) not null unique,
Senha varchar(255) not null
);

create table Tarefa(
Id_Tarefa int primary key auto_increment,
Id_Usuario int not null,
TextoTarefa varchar(1000) not null,
Categoria varchar(50) not null default "Geral",
DataCriacao timestamp default current_timestamp,
StatusConclusao bool not null default false,
foreign key (Id_Usuario) references Usuario(Id_Usuario) on delete cascade
);


create table ResetSenhaToken (
    Id_TokenReset int primary key auto_increment,
    Email varchar(100) not null, 
    Token varchar(255) not null unique, 
    DataExpiracao datetime not null, 
    Usado boolean  default false
);


CREATE TABLE usuario_pendente (
    Id_Pendente int primary key auto_increment,
    Nome varchar(100) not null,
    Email varchar(100) not null,
    SenhaHash varchar(255) not null,
    Token varchar(255) not null unique,
    DataExpiracao datetime not null
);