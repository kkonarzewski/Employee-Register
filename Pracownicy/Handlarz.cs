using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal enum Skutecznosc
{
    Niska = 1,
    Srednia = 2,
    Wysoka = 3,
}

internal class Handlarz: Pracownik
{
    private int wysokosc_prowizji;
    private Skutecznosc skutecznosc;
    public Handlarz(int id, string imie, string nazwisko, int wiek, int doswiadczenie,
        string ulica, string nr_budynku, string nr_lokalu, string miasto, int wysokosc_prowizji, int skutecznosc)
        : base(id, imie, nazwisko, wiek, doswiadczenie, ulica, nr_budynku, nr_lokalu, miasto)
    {
        if (wysokosc_prowizji < 0 || wysokosc_prowizji > 100)
        {
            throw new InvalidDataException();
        }
        this.wysokosc_prowizji = wysokosc_prowizji;
        if (skutecznosc < 1 || skutecznosc > 3)
        {
            throw new InvalidDataException();
        }
        this.skutecznosc = (Skutecznosc)skutecznosc;

    }
    public override string ToString()
    {
        return base.ToString() + wysokosc_prowizji.ToString()
            + "% " + skutecznosc.ToString() + " HA";
    }
    public override int Wartosc()
    {
        return (30 + ((int)this.skutecznosc)*30) * this.Doswiadczenie;
    }
}
