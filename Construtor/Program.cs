Console.WriteLine("Construtores");

Aluno aluno = new("Maria",22,"feminino", "sim");

//operador (cond ? expre1_se_true : expre2_se_false)
Console.WriteLine(aluno.Nome );
Console.WriteLine(aluno.Idade );
Console.WriteLine(aluno.Sexo );
Console.WriteLine(aluno.Aprovado);
public class Aluno
{
    public Aluno(string nome, int idade, string sexo, string aprovado)
    {
        Nome = nome;
        Idade = idade;
        Sexo = sexo;
        Aprovado = aprovado;
  }

    public string? Nome;
    public int Idade;
    public string? Sexo;
    public string? Aprovado;

}