
Console.WriteLine("Argumentos nomeados");

Email email = new();
email.Enviar("lucas@gmail.com", "Reunião de orçamento", "Urgente");

//argumentos nomeados
// pode colocar os parametros em qualquer ordem que o compilador colocará na ordem correta
email.Enviar(destino: "lucasfonte@gmail.com", titulo: "Reunião de orçamento", assunto: "urgente");

public class Email
{
    public void Enviar(string destino, string titulo, string assunto)
    {
        Console.WriteLine($"\nPara: {destino} - {titulo} \n Assunto: {assunto}");
    }
}
