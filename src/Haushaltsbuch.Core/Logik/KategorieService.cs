using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Logik;

/// <summary>Legt Kategorien an, benennt sie um und löscht sie (REQ-06).</summary>
public class KategorieService
{
    private readonly Datenbestand _bestand;

    /// <summary>Erzeugt den Service für einen Datenbestand.</summary>
    public KategorieService(Datenbestand bestand)
    {
        _bestand = bestand;
    }

    /// <summary>Liefert alle Kategorien, nach Namen sortiert.</summary>
    public IReadOnlyList<Kategorie> Alle()
    {
        return _bestand.Daten.Kategorien.OrderBy(k => k.Name).ToList();
    }

    /// <summary>Legt eine neue Kategorie an.</summary>
    /// <exception cref="EingabeException">Der Name ist ungültig oder schon vergeben.</exception>
    public Kategorie Anlegen(string name)
    {
        string bereinigt = Eingabepruefung.PruefeKategoriename(name);
        PruefeNameIstFrei(bereinigt, eigeneId: null);

        var kategorie = new Kategorie { Name = bereinigt };
        _bestand.Daten.Kategorien.Add(kategorie);
        _bestand.Speichern();
        return kategorie;
    }

    /// <summary>Benennt eine Kategorie um. Ihre Buchungen bleiben ihr zugeordnet.</summary>
    /// <exception cref="EingabeException">Der Name ist ungültig oder schon vergeben.</exception>
    public void Umbenennen(Guid id, string neuerName)
    {
        string bereinigt = Eingabepruefung.PruefeKategoriename(neuerName);
        PruefeNameIstFrei(bereinigt, eigeneId: id);

        _bestand.Daten.Kategorien.Single(k => k.Id == id).Name = bereinigt;
        _bestand.Speichern();
    }

    /// <summary>Löscht eine Kategorie ohne Buchungen.</summary>
    /// <exception cref="EingabeException">Zu der Kategorie gibt es noch Buchungen.</exception>
    public void Loeschen(Guid id)
    {
        if (_bestand.Daten.Buchungen.Any(b => b.KategorieId == id))
        {
            throw new EingabeException(
                "Diese Kategorie hat noch Buchungen und kann deshalb nicht gelöscht werden.");
        }

        _bestand.Daten.Kategorien.RemoveAll(k => k.Id == id);
        _bestand.Speichern();
    }

    private void PruefeNameIstFrei(string name, Guid? eigeneId)
    {
        bool vergeben = _bestand.Daten.Kategorien.Any(k =>
            k.Id != eigeneId && k.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));

        if (vergeben)
        {
            throw new EingabeException($"Es gibt schon eine Kategorie mit dem Namen „{name}“.");
        }
    }
}
