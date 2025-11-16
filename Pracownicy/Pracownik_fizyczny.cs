using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Pracownik_fizyczny: Pracownik
{
    private int sila_fizyczna;
    public Pracownik_fizyczny(int id, string imie, string nazwisko, int wiek,
        int doswiadczenie, string ulica, string nr_budynku, string nr_lokalu, string miasto,
        int sila_fizyczna)
        : base(id, imie, nazwisko, wiek, doswiadczenie, ulica, nr_budynku, nr_lokalu, miasto)
    {
        if (sila_fizyczna < 1 || sila_fizyczna > 100)
        {
            throw new InvalidDataException();
        }
        this.sila_fizyczna = sila_fizyczna;
    }

    public override string ToString()
    {
        return base.ToString() + sila_fizyczna.ToString() + " PF";
    }
    public override int Wartosc()
    {
        return this.Doswiadczenie * this.sila_fizyczna / this.Wiek;
    }
}
