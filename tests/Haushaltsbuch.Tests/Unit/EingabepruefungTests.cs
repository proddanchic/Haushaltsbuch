using Haushaltsbuch.Core.Logik;

namespace Haushaltsbuch.Tests.Unit;

[Trait("Anforderung", "REQ-01")]
public class EingabepruefungTests
{
    [Theory]
    [InlineData("25,50", 2550)]
    [InlineData("200", 20000)]
    [InlineData(" 0,01 ", 1)]
    [InlineData("1000000", 100000000)]
    public void LeseBetrag_GueltigerText_LiefertBetrag(string text, int erwarteteCent)
    {
        Assert.Equal(erwarteteCent / 100m, Eingabepruefung.LeseBetrag(text));
    }

    [Theory(DisplayName = "TC-01.2 Ungültiger Betrag wird abgelehnt")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("25.50")]
    [InlineData("1,234")]
    [InlineData("1000000,01")]
    public void LeseBetrag_UngueltigerText_LoestFehlerAus(string? text)
    {
        Assert.Throws<EingabeException>(() => Eingabepruefung.LeseBetrag(text));
    }

    [Fact]
    public void PruefeBeschreibung_100Zeichen_IstErlaubt()
    {
        Eingabepruefung.PruefeBeschreibung(new string('x', 100));
    }

    [Fact]
    public void PruefeBeschreibung_101Zeichen_LoestFehlerAus()
    {
        Assert.Throws<EingabeException>(
            () => Eingabepruefung.PruefeBeschreibung(new string('x', 101)));
    }
}
