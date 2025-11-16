using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Pracownik_biurowy : Pracownik
{
    private int id_biurowe;
    private int intelekt;
    public Pracownik_biurowy(int id, string imie, string nazwisko, int wiek,
        int doswiadczenie, string ulica, string nr_budynku, string nr_lokalu, string miasto,
        int id_biurowe, int intelekt)
        : base(id, imie, nazwisko, wiek, doswiadczenie, ulica, nr_budynku, nr_lokalu, miasto)
    {
        this.id_biurowe = id_biurowe;
        if (intelekt < 70 || intelekt > 150)
        {
            throw new InvalidDataException();
        }
        this.intelekt = intelekt;
    }

    public override string ToString()
    {
        return base.ToString() + id_biurowe.ToString()
            + " " + intelekt.ToString() + " PB";
    }

    public override int Wartosc()
    {
        return this.intelekt * this.Doswiadczenie;
    }
}
