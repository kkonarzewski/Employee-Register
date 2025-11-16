using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Pracownicy;

abstract public class Pracownik
{
    private int id;
    private string imie;
    private string nazwisko;
    private int wiek;
    private int doswiadczenie;
    private string ulica;
    private string nr_budynku;
    private string nr_lokalu;
    private string miasto;

    public int Id => id;
    public string Imie => imie;
    public string Nazwisko => nazwisko;
    public int Wiek => wiek;
    public int Doswiadczenie => doswiadczenie;
    public string Ulica => ulica;
    public string NrBudynku => nr_budynku;
    public string NrLokalu => nr_lokalu;
    public string Miasto => miasto;

    protected Pracownik(int id, string imie, string nazwisko, int wiek, 
        int doswiadczenie, string ulica, string nr_budynku, string nr_lokalu, string miasto)
    {
        this.id = id;
        this.imie = imie;
        this.nazwisko = nazwisko;
        this.wiek = wiek;
        this.doswiadczenie = doswiadczenie;
        this.ulica = ulica;
        this.nr_budynku = nr_budynku;
        this.nr_lokalu = nr_lokalu;
        this.miasto = miasto;
    }

    public override string ToString()
    {
        return id.ToString() + " " + imie + " " + nazwisko + " " 
            + wiek.ToString() + " " + doswiadczenie.ToString() + " " + ulica + " " 
            + nr_budynku + " " + nr_lokalu + " " + miasto + " ";
    }
    public abstract int Wartosc();
}
