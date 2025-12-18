Console.WriteLine("Métodos");

MinhaClasse minhaClasse = new();
// valores do argumento
minhaClasse.Saudacao("Maria", DateTime.Now.ToShortDateString());
public class MinhaClasse
{
    //os parametros do metodo
    public void Saudacao(string nome, string data)
    {
        Console.WriteLine(nome);
        Console.WriteLine(data);

    }
}
