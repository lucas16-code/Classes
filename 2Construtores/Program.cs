
Console.WriteLine("Construtores 2");

Time time = new("Flamengo",1985,"Zico","Gabigol");

Console.WriteLine(time.Nome);
Console.WriteLine(time.Fundacao);
Console.WriteLine(time.Idolo);
Console.WriteLine(time.MaiorArtilheiro);

public class Time
{
    public Time(string nome, int fundacao, string idolo, string maiorArtilheiro)
    {
        Nome = nome;
        Fundacao = fundacao;
        Idolo = idolo;
        MaiorArtilheiro = maiorArtilheiro;
    }
    public string? Nome;

    public int Fundacao;
    public string? Idolo;
    public string? MaiorArtilheiro;




}
