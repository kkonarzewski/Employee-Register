using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Sortowanie_wszystko : Sortowanie_interfejs
{
    public void Sortowanie(Rejestr rejestr)
    {
        Dictionary<int, Pracownik> posortowany_rejestr = rejestr.Pracownicy.OrderByDescending(pair =>
        pair.Value.Doswiadczenie).ThenBy(pair => pair.Value.Wiek).ThenBy(pair =>
        pair.Value.Nazwisko).ToDictionary(pair => pair.Key, pair => pair.Value);
        posortowany_rejestr.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
    }
}
