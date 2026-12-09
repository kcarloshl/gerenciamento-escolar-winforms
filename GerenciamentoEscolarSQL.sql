
CREATE DATABASE IF NOT EXISTS GerenciamentoEscolar
CHARACTER SET utf8mb4;

USE GerenciamentoEscolar;

CREATE TABLE Aluno (
    IdAluno INT AUTO_INCREMENT PRIMARY KEY,
    Matricula VARCHAR(20) NOT NULL UNIQUE,
    Nome VARCHAR(120) NOT NULL,
    DataNascimento DATE NOT NULL,
    Email VARCHAR(150) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE Professor (
    IdProfessor INT AUTO_INCREMENT PRIMARY KEY,
    IdentificacaoFuncional VARCHAR(30) NOT NULL UNIQUE,
    Nome VARCHAR(120) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    AreaAtuacao VARCHAR(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE Disciplina (
    IdDisciplina INT AUTO_INCREMENT PRIMARY KEY,
    Codigo VARCHAR(20) NOT NULL UNIQUE,
    Nome VARCHAR(120) NOT NULL,
    CargaHoraria INT NOT NULL CHECK (CargaHoraria >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE MatriculaAluno (
    IdAluno INT NOT NULL,
    IdDisciplina INT NOT NULL,
    PRIMARY KEY (IdAluno, IdDisciplina),
    FOREIGN KEY (IdAluno) REFERENCES Aluno(IdAluno),
    FOREIGN KEY (IdDisciplina) REFERENCES Disciplina(IdDisciplina)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE VinculoProfessor (
    IdProfessor INT NOT NULL,
    IdDisciplina INT NOT NULL,
    PRIMARY KEY (IdProfessor, IdDisciplina),
    FOREIGN KEY (IdProfessor) REFERENCES Professor(IdProfessor),
    FOREIGN KEY (IdDisciplina) REFERENCES Disciplina(IdDisciplina)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE USER 'app_gerenciamento'@'localhost'
IDENTIFIED BY 'escolarlocal';

GRANT SELECT, INSERT, UPDATE, DELETE
ON GerenciamentoEscolar.*
TO 'app_gerenciamento'@'localhost';