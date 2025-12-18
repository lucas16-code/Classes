using System;


public class Carro
{
    public string? Nome;
    public string? Modelo;
    public int Ano;
    public int Potencia;

    public void AumentarPotencia(ref int Potencia)
    {
        Potencia += 5;

    }

}

public class Program
{
    public static void Main()
    {
        Carro carro = new();
        carro.Nome = "Fiat";
        carro.Modelo = "Argo";
        carro.Ano = 2023;
        carro.Potencia = 100;


        Console.WriteLine($"Carro: {carro.Nome} {carro.Modelo} ({carro.Ano})");
        Console.WriteLine("Potência original: " + carro.Potencia + " cv");

        carro.AumentarPotencia(ref carro.Potencia);
        Console.WriteLine("Nova pot: " + carro.Potencia + " cv");
    }
}
