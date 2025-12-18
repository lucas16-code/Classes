Console.WriteLine("Passando argumentos por valor");
int x = 20;
Console.WriteLine("O valor de x antes de dobrar é " + x);
Calculo calc = new();
calc.Dobrar(x);
Console.WriteLine("O valor de x depois de dobrar é " + x);
Console.ReadKey();
public class Calculo
{
    public void Dobrar(int y)
    {
        y = y* 2;
        Console.WriteLine("o valor após dobrar de x é "+ y);

    }
}
