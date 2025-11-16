using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

internal class Usun_pracownika : Identyfikator
{
    public void Wykonaj(Rejestr rejestr, int identyfikator)
    {
        rejestr.Usun(identyfikator);
    }
}
