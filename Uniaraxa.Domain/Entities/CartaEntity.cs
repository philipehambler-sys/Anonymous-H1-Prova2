namespace Uniaraxa.Domain.Entities;

public class Carta
{
    public int Id { get; set; }
    public string NomeCrianca { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string PresenteDesejado { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public int Idade { get; set; }
}