

CREATE TABLE Alunos (
    IdAluno INT PRIMARY KEY IDENTITY(1,1),
    Nome NVARCHAR(100) NOT NULL,
    DataNascimento DATE NOT NULL
);

 
CREATE TABLE Notas (
    IdNota INT PRIMARY KEY IDENTITY(1,1),
    IdAluno INT NOT NULL,
    Disciplina NVARCHAR(50) NOT NULL,
    Nota DECIMAL(4,2) NOT NULL,
    FOREIGN KEY (IdAluno) REFERENCES Alunos(IdAluno)
);

INSERT INTO Alunos (Nome, DataNascimento) VALUES
('Vitor Matheus', '2005-03-10'),
('Tche Souza', '2004-07-21'),
('Alguem Costa', '2003-12-01')


INSERT INTO Notas (IdAluno, Disciplina, Nota) VALUES
(1, 'Matemática', 8.5),
(1, 'Português', 7.0),
(2, 'Matemática', 6.5)

SELECT 
    A.IdAluno,
    A.Nome,
    N.Disciplina,
    N.Nota
FROM Alunos AS A
INNER JOIN Notas AS N
    ON A.IdAluno = N.IdAluno;

SELECT 
    Disciplina,
    AVG(Nota) AS MediaNotas
FROM Notas
GROUP BY Disciplina;


SELECT 
    A.IdAluno,
    A.Nome,
    AVG(N.Nota) AS MediaAluno
FROM Alunos AS A
INNER JOIN Notas AS N
    ON A.IdAluno = N.IdAluno
GROUP BY A.IdAluno, A.Nome
HAVING AVG(N.Nota) > 7;

SELECT 
    A.IdAluno,
    A.Nome
FROM Alunos AS A
LEFT JOIN Notas AS N
    ON A.IdAluno = N.IdAluno
WHERE N.IdNota IS NULL;


