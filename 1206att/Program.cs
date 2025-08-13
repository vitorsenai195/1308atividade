using _1206att;

Aluno aluno = new Aluno("Tche", 17, 10);
Console.WriteLine($"{aluno.Nome},{aluno.Nota},{aluno.Idade}");
aluno.Apresentar();

Professor professor = new Professor("Alguem",45, 800);
Console.WriteLine($"{professor.Nome},{professor.Salario},{aluno.Idade}");
professor.Apresentar();
