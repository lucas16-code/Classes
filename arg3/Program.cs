using System.Reflection.Metadata.Ecma335;

Console.WriteLine("Argumento por out");

Console.WriteLine("Informe o valor do raio: ");
double raio = Convert.ToDouble(Console.ReadLine());

Circulo circ = new();
double perimetro = circ.areaCirculoPerimetro(raio, out double area);

Console.WriteLine($"A area do circulo é {area:F2}");
Console.WriteLine($"o perimetro do circulo é {perimetro:F2}");
public class Circulo
{
    public double areaCirculoPerimetro(double raio, out double area)
    {
        area = Math.PI * Math.Pow(raio, 2);
        double perimetro = 2 * Math.PI * raio;
        return perimetro;
    }

}