Console.WriteLine("Passando argumentos por referencia ");
int x = 20;
Console.WriteLine("O valor antes de dobrar de x é: " +x);

Calculo calc = new();
calc.dobrar(ref x);
Console.WriteLine("O valor após dobrar de x é: " +x);
public class Calculo
{
    public void dobrar(ref int y)
    {
        y *= 2;
        Console.WriteLine("O valor de x é " + y);

    }
}

// a diferença do arg 1 pro arg 2 é que no arg 2, a referencia mudar o valor de x na memória.