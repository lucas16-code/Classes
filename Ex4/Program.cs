
Console.WriteLine("Praticando");
Info info = new();
info.ExibirInfo("Esportivo", "Ford", "Mustang", potencia: 330);

public class Info
{
    public void ExibirInfo(string modelo, string montadora, string marca, int potencia, int ano = 2024)
    {
        Console.WriteLine($"{modelo} {montadora} {marca} {ano} {potencia}CV");
    }
}

//passando variaveis por opção