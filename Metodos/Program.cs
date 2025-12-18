Console.WriteLine("Métodos");

MinhaClasse minhaClasse = new();
//ou MinhaClasse minhaClasse = new MinhaClasse();

minhaClasse.Saudacao();
minhaClasse.ExibirDataAtual();





class MinhaClasse
{
    internal static void minhaClasse()
    {
        throw new NotImplementedException();
    }

    public void ExibirDataAtual()
    {
        Console.WriteLine(DateTime.Now.ToShortDateString());
    }
    public void Saudacao()
    {
        Console.WriteLine("Seja bem vindo");
        Console.WriteLine("Você está programando");

    }
}