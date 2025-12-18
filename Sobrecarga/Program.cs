
using Microsoft.VisualBasic;

Console.WriteLine("Cadastro de Cliente");
Cadastro cadastro = new();

var cliente = cadastro.Registro();

cadastro.ExibirDados(cliente);

cadastro.ExibirDados("Cliente registrado com sucesso: ", cliente);

public class Cliente
{
    public string? Nome;
    public int Idade;
    public decimal Renda;

    public Cliente(string? nome, int idade, decimal renda)
    {
        Nome = nome;
        Idade = idade;
        Renda = renda;

    }

}

public class Cadastro
{
    public Cliente Registro()
    {
        Console.WriteLine("Digite seu nome: ");
        string? nome = Console.ReadLine();

        Console.WriteLine("Digite sua idade: ");
        int idade = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite sua renda: ");
        decimal renda = Convert.ToDecimal(Console.ReadLine());

        Cliente cliente = new Cliente(nome, idade, renda);
        return cliente;
    }
     public void ExibirDados(Cliente cliente)
    {
        Console.WriteLine($"\nNome: {cliente.Nome}");
        Console.WriteLine($"Idade: {cliente.Idade}");
        Console.WriteLine($"Renda: {cliente.Renda.ToString("c")}");
    }
     public void ExibirDados(string texto, Cliente cliente)
    {
        Console.WriteLine($"\n{texto}{cliente.Nome} - Renda: {cliente.Renda.ToString("c")}");
    }
}