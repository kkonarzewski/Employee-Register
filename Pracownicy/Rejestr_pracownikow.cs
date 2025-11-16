using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Rejestr_pracownikow
{
    public readonly Rejestr pracownicy = new();

    public void Dodaj(Klasa[] dzialanie, Pracownik[] pracownik)
    {
        for (int i = 0; i < pracownik.Length; i++)
        {
            dzialanie[i].Wykonaj(pracownicy, pracownik[i]);
        }
    }
    public void Usun(Identyfikator dzialanie, int identyfikator)
    {
        dzialanie.Wykonaj(pracownicy, identyfikator);
    }
    public void Sortowanie(Sortowanie_interfejs sortowanie)
    {
        sortowanie.Sortowanie(pracownicy);
    }
    public void Sortowanie_wzorzec(Sortowanie_wzorzec sortowanie, Pracownik wzorzec)
    {
        sortowanie.Sortuj(pracownicy, wzorzec);
    }
}
