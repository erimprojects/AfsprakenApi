namespace AfsprakenApi.Models;

public class Afspraak
{
    public int Id { get; set; }
    public DateTime Starttijd { get; set; }            // wanneer begint de afspraak

    // Relatie met Behandeling:
    public int BehandelingId { get; set; }             // foreign key: verwijst naar Behandeling.Id
    public Behandeling? Behandeling { get; set; }      // navigatie: het hele Behandeling-object

    // Van wie is de afspraak? Komt in stap 5 van Identity (ingelogde gebruiker)
    public string KlantId { get; set; } = string.Empty;
}