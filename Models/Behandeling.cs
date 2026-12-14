namespace AfsprakenApi.Models;

public class Behandeling
{
    public int Id {get; set;}
    public string Naam {get; set;} = string.Empty;
    public decimal Prijs {get; set;}
    public int DuurMinuten {get; set;}

    public List<Afspraak> Afspraken {get; set;} = new();// navigatie alle afspraken met deze behandeling
}