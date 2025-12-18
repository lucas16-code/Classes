Console.WriteLine("Parametros");

Aluno aluno = new();

Console.WriteLine("Nome:");
aluno.Nome = Console.ReadLine();
Console.WriteLine("Idade:");
aluno.Idade = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Sexo:");
aluno.Sexo = Console.ReadLine();
Console.WriteLine("Aprovado Sim ou Não:");
aluno.Aprovado = Console.ReadLine();

Curso curso = new();
curso.Resultado(aluno);

public class Aluno
{
    public string? Nome;
    public int Idade;
    public string? Sexo;
    public string? Aprovado;
}

public class Curso
{
    public void Resultado(Aluno aluno)
    {
        Console.WriteLine($"\nO aluno {aluno.Nome}, sexo {aluno.Sexo} com {aluno.Idade} anos");
        if (aluno.Aprovado == "Sim")
        {

            Console.WriteLine("Foi aprovado");
        }
        else{


            Console.WriteLine("foi reprovado");}
                
            
        
    }
}
