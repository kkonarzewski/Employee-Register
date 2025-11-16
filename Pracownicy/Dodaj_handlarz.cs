using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

public class Dodaj_handlarz : Klasa
{
    public void Wykonaj(Rejestr rejestr, Pracownik pracownik)
    {
        rejestr.Dodaj((Handlarz)pracownik);
    }
}
