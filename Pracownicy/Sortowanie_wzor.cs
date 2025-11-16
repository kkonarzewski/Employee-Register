using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Sortowanie_wzor : Sortowanie_wzorzec
{
    public void Sortuj(Rejestr rejestr, Pracownik wzorzec)
    {
        foreach (var item in rejestr.Pracownicy.Values)
        {
            if ((item.Imie == wzorzec.Imie || wzorzec.Imie == "_") &&
                 (item.Nazwisko == wzorzec.Nazwisko || wzorzec.Nazwisko == "_") &&
                 (item.Wiek == wzorzec.Wiek || wzorzec.Wiek == -1) &&
                 (item.Doswiadczenie == wzorzec.Doswiadczenie || wzorzec.Doswiadczenie == -1) &&
                 (item.Ulica == wzorzec.Ulica || wzorzec.Ulica == "_") &&
                 (item.NrBudynku == wzorzec.NrBudynku || wzorzec.NrBudynku == "_") &&
                 (item.NrLokalu == wzorzec.NrLokalu || wzorzec.NrLokalu == "_") &&
                 (item.Miasto == wzorzec.Miasto || wzorzec.Miasto == "_"))
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
}
