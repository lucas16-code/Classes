Console.WriteLine("Carro");

Fiat carro = new();
carro.montadora = "Fiat";
carro.modelo = "Argo";
carro.marca = "Sedan";
carro.ano = 2020;
carro.potencia = 270;

Console.WriteLine($"{carro.montadora} {carro.modelo} {carro.marca} + {carro.ano} {carro.potencia} CV");
carro.Acelerar();

public class Fiat
{
    public string? montadora;
    public string? modelo;
    public string? marca;
    public int ano;
    public int potencia;

    public void Acelerar()
    {
        Console.WriteLine("Acelerando "+marca);
    }

}

