using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Dodaj_prac_biurowy: Klasa
{
    public void Wykonaj(Rejestr rejestr, Pracownik pracownik)
    {
        rejestr.Dodaj((Pracownik_biurowy)pracownik);
    }
}
