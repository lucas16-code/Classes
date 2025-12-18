using System.Security.Cryptography.X509Certificates;

Console.WriteLine("Carro Ford");

Ford carro = new("Ford", "Fusion", "Sedã", 2024, 330);
Console.WriteLine($"{carro.Montadora} {carro.Marca} {carro.Modelo} {carro.Ano} {carro.Potencia} CV");

carro.Acelerar();



public class Ford
{
    public string? Montadora;
    public string? Marca;
    public string? Modelo;
    public int Ano;
    public int Potencia;

    public Ford(string? Montadora, string? Modelo, string? Marca, int Ano, int Potencia)
    {
        this.Montadora = Montadora;
        this.Modelo = Modelo;
        this.Marca = Marca;
        this.Ano = Ano;
        this.Potencia = Potencia;

    }

    public void Acelerar()
    {
        Console.WriteLine("Acelerando " + Marca);
    }
}

    