using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracownicy;

public class Rejestr
{
    private Dictionary<int, Pracownik> pracownicy = new Dictionary<int, Pracownik>();

    public Dictionary<int, Pracownik> Pracownicy => pracownicy;
    public void Dodaj(Pracownik pracownik)
    {
        if (pracownicy.ContainsKey(pracownik.Id))
        {
            throw new InvalidDataException();
        } else
        {
            pracownicy[pracownik.Id] = pracownik;
        }
    }
    public void Usun(int identyfikator)
    {
        if (pracownicy.ContainsKey(identyfikator))
        {
            pracownicy.Remove(identyfikator);
        }
    }
    public bool ZawieraKlucz(int klucz)
    {
        if (pracownicy.ContainsKey(klucz))
        {
            return true;
        }
        else { return false; }
    }
}
