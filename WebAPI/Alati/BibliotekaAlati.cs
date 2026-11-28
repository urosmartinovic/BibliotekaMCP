using System.ComponentModel;
using Application.Knjige;
using Domain;
using MediatR;
using ModelContextProtocol.Server;

namespace WebAPI.Alati;

[McpServerToolType]
public class BibliotekaAlati
{
    private readonly IMediator _mediator;

    public BibliotekaAlati(IMediator mediator)
    {
        _mediator = mediator;
    }

    [McpServerTool]
    [Description("Vraća kompletan katalog svih knjiga u biblioteci, uključujući i one koje su trenutno zauzete (DostupnoPrimeraka = 0). Koristi ovaj alat samo kada korisnik traži uvid u ceo fond biblioteke bez filtera.")]
    public async Task<List<Knjiga>> VratiSveKnjige()
    {
        return await _mediator.Send(new VratiSveKnjigeQuery());
    }

    [McpServerTool]
    [Description("Vraća isključivo knjige koje su trenutno slobodne i dostupne za iznajmljivanje (DostupnoPrimeraka > 0). Ne vraća zauzete knjige. Koristi ovaj alat kada korisnik pita koje knjige može odmah da iznajmi ili koje su slobodne.")]
    public async Task<List<Knjiga>> VratiSlobodneKnjige(
        [Description("Opcioni filter po stručnoj oblasti ili temi knjige (npr. '.NET', 'Baze podataka', 'Softversko inženjerstvo'). Ostavi null za sve oblasti.")] string? oblast = null)
    {
        return await _mediator.Send(new VratiSlobodneKnjigeQuery(oblast));
    }

    [McpServerTool]
    [Description("Pretražuje sve knjige u katalogu po delu naslova ili imenu autora, bez obzira na to da li su trenutno slobodne ili zauzete. Koristi ovaj alat kada korisnik traži konkretnu knjigu po nazivu ili autoru, ili proverava da li biblioteka uopšte poseduje neki naslov.")]
    public async Task<List<Knjiga>> PretraziKnjige(
        [Description("Tekstualni pojam za pretragu u naslovu knjige ili imenu autora (npr. 'Mikroservisi', 'Robert C. Martin', 'C#').")] string pojam)
    {
        return await _mediator.Send(new PretraziKnjigeQuery(pojam));
    }
}



/*
// =========================================================================
// VERZIJA 1 (Loši nazivi metoda i nejasni opisi — izaziva grešku modela)
// =========================================================================

[McpServerTool]
[Description("Vraća knjige.")]
public async Task<List<Knjiga>> GetBooks1()
{
    return await _mediator.Send(new VratiSveKnjigeQuery());
}

[McpServerTool]
[Description("Uzima knjige po filteru.")]
public async Task<List<Knjiga>> GetBooks2(string? oblast = null)
{
    return await _mediator.Send(new VratiSlobodneKnjigeQuery(oblast));
}

[McpServerTool]
[Description("Traži knjige.")]
public async Task<List<Knjiga>> FindBooks(string pojam)
{
    return await _mediator.Send(new PretraziKnjigeQuery(pojam));
}
*/