using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Wyswietl: Sortowanie_interfejs
{
    public void Sortowanie(Rejestr rejestr)
    {
        rejestr.Pracownicy.Select(i => $"{i.Value}" + " " + i.Value.Wartosc().ToString()).ToList().ForEach(Console.WriteLine);
    }
}
