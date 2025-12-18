Console.WriteLine("Classes e Métodos");

Pessoa p1 = new Pessoa();
//pode usar tbm Pessoa p1 = new(), ou tbm var = new Pessoa()
p1.Nome = "Lucas";
p1.Idade = 23;
p1.Sexo = "Masculino";

Console.WriteLine($"{p1.Nome} {p1.Idade} {p1.Sexo}");

class Pessoa
{
    public string? Nome;
    public int Idade;
    public string? Sexo;
}



