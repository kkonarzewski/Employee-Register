using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Newtonsoft.Json.Linq;

namespace Pracownicy
{
    [TestClass]
    public class PracownikTest
    {
        private Rejestr_pracownikow? _sut = new();
        [TestInitialize]
        public void testInit()
        {
            _sut.Dodaj(new Klasa[] { new Dodaj_handlarz(),
                new Dodaj_prac_biurowy(), new Dodaj_handlarz(), new Dodaj_prac_biurowy(),
                new Dodaj_prac_fizyczny(), new Dodaj_prac_fizyczny(),
                new Dodaj_prac_fizyczny(), new Dodaj_handlarz(), new Dodaj_handlarz() },
                new Pracownik[] { new Handlarz(1, "Jan", "Nowak", 30, 10, "Polna", "14", "5a", "Katowice", 10, 2),
                    new Pracownik_biurowy(2, "Adam", "Nowicki", 35, 12, "Wrzosowa", "17", "8b", "Krakow", 1, 90),
                    new Handlarz(3, "Grzegorz", "Kowalski", 40, 5, "Sloneczna", "25", "88", "Wroclaw", 10, 2),
                    new Pracownik_biurowy(4, "Janek", "Narloch", 45, 14, "Lipowa", "46", "17c", "Krakow", 2, 110),
                    new Pracownik_fizyczny(6, "Andrzej", "Kowal", 45, 14, "Poprzeczna", "27", "34a", "Katowice", 80),
                    new Pracownik_fizyczny(7, "Janek", "Adamski", 45, 12, "Krotka", "34", "57c", "Wroclaw", 57),
                    new Pracownik_fizyczny(8, "Wieslaw", "Zawadzki", 40, 12, "Krotka", "34", "42d", "Krakow", 75),
                    new Handlarz(9, "Marian", "Czapiewski", 35, 5, "Sloneczna", "37", "34", "Wroclaw", 12, 3),
                    new Handlarz(10, "Marcin", "Abramski", 35, 5, "Kosciuszki", "5", "10b", "Warszawa", 15, 3),
                });
        }

        [TestMethod]
        public void CheckIfCanCreateSut()
        {
            Assert.IsNotNull(_sut);
        }
        [TestMethod]
        public void DodajPracownikaFizycznego()
        {
            _sut.Dodaj(new[] { new Dodaj_prac_fizyczny() },
                new[] { new Pracownik_fizyczny(5, "Andrzej", "Kowal", 45, 14, "Poprzeczna", "27", "34a", "Katowice", 80) });
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
            Assert.IsTrue(_sut.pracownicy.ZawieraKlucz(1));
        }
        [TestMethod]
        public void DodajPracownikaFizycznegoSilaPozaPrzedzialem()
        {
            try
            {
                _sut.Dodaj(new[] { new Dodaj_prac_fizyczny() },
                new[] { new Pracownik_fizyczny(5, "Andrzej", "Kowal", 45, 14, "Poprzeczna", "27", "34a", "Katowice", 120) });
                Assert.Fail("no exception thrown");
            }
            catch (Exception ex)
            {
                Assert.IsTrue(ex is InvalidDataException);
            }
        }
        [TestMethod]
        public void DodajPracownikaBiurowego()
        {
            _sut.Dodaj(new[] { new Dodaj_prac_biurowy() },
                new[] { new Pracownik_biurowy(5, "Andrzej", "Kowal", 45, 14, "Poprzeczna", "27", "34a", "Katowice", 1, 90) });
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
            Assert.IsTrue(_sut.pracownicy.ZawieraKlucz(1));
        }
        [TestMethod]
        public void DodajPracownikaBiurowegoIntelektPozaPrzedzialem()
        {
            try
            {
                _sut.Dodaj(new[] { new Dodaj_prac_biurowy() },
                new[] { new Pracownik_biurowy(5, "Andrzej", "Kowal", 45, 14, "Poprzeczna", "27", "34a", "Katowice", 1, 160) });
                Assert.Fail("no exception thrown");
            }
            catch (Exception ex)
            {
                Assert.IsTrue(ex is InvalidDataException);
            }
        }
        [TestMethod]
        public void DodajHandlarza()
        {
            _sut.Dodaj(new[] { new Dodaj_handlarz() },
                new[] { new Handlarz(5, "Andrzej", "Kowal", 45, 14, "Poprzeczna", "27", "34a", "Katowice", 10, 2) });
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
            Assert.IsTrue(_sut.pracownicy.ZawieraKlucz(1));
        }
        [TestMethod]
        public void UsunPracownikaOPodanymIdentyfikatorze()
        {
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
            _sut.Usun(new Usun_pracownika(), 2);
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
            Assert.IsFalse(_sut.pracownicy.ZawieraKlucz(2));
        }
        [TestMethod]
        public void SortowaniePoDoswiadczeniuMalejaco()
        {
            _sut.Sortowanie(new Sortowanie_doswiadczenie());
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
        }
        [TestMethod]
        public void SortowaniePoWiekuRosnaco()
        {
            _sut.Sortowanie(new Sortowanie_wiek());
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
        }
        [TestMethod]
        public void SortowaniePoNazwisku()
        {
            _sut.Sortowanie(new Sortowanie_nazwisko());
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
        }
        [TestMethod]
        public void PotrojneSortowanie()
        {
            _sut.Sortowanie(new Sortowanie_wszystko());
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
        }
        [TestMethod]
        public void WyswietlWrazZWartoscia()
        {
            _sut.Sortowanie(new Wyswietl());
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
        }
        [TestMethod]
        public void SortujPoWzorcu()
        {
            _sut.Sortowanie_wzorzec(new Sortowanie_wzor(), new Pracownik_fizyczny(-1, "_", "_", -1, -1, "_", "_", "_", "Krakow", 10 ));
            Console.WriteLine();
            _sut.pracownicy.Pracownicy.Select(i => $"{i.Value}").ToList().ForEach(Console.WriteLine);
        }
    }
}