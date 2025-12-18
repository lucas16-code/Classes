
Console.WriteLine("Return volta\n");
Calculadora cac = new();
//cac.Soma(10, 2);
//cac.Subtracao(10, 2);
//cac.Multiplicacao(10, 2);
//cac.Divisao(10, 2);
Console.WriteLine("Soma: " + cac.Soma(10, 2));
Console.WriteLine("Subtracao: " + cac.Subtracao(10, 2));
Console.WriteLine("Multiplicação: " + cac.Multiplicacao(10, 2));
Console.WriteLine("Divisao: " + cac.Divisao(10, 2));

public class Calculadora
{
    public int Soma(int n1, int n2)
    {
        return n1 + n2;
    }

    public int Subtracao(int n1, int n2)
    {
        return n1 - n2;
    }

    public int Multiplicacao(int n1, int n2)
    {
        return n1 * n2;
    }

    public int Divisao(int n1, int n2)
    {
        return n1 / n2;
    }
}







