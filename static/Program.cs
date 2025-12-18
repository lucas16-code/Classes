Console.WriteLine("Static");

var soma = Calculadora.Soma(10, 10);
var subtracao = Calculadora.Subtracao(10, 10);
var multiplicacao = Calculadora.Multiplicacao(10, 10);
var divisao = Calculadora.Divisao(10, 10);

Console.WriteLine(soma);
Console.WriteLine(subtracao);
Console.WriteLine(multiplicacao);
Console.WriteLine(divisao);
public class Calculadora
{
    public static int Soma(int n1, int n2)
    {
        return n1 + n2;
    }

    public static int Subtracao(int n1, int n2)
    {
        return n1 - n2;
    }

    public static int Multiplicacao(int n1, int n2)
    {
        return n1 * n2;
    }

    public static int Divisao(int n1, int n2)
    {
        return n1 / n2;
    }
}

