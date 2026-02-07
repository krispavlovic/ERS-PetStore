using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    public sealed class MainMenu
    {
        private readonly IAutorizacijaServis _autorizacijaServis;
        private readonly ILjubimacServis _ljubimacServis;
        private readonly IRacunServis _racunServis;
        private readonly IProdajniServisIzbor _prodajniServis;

        private Korisnik? _trenutniKorisnik;

        public MainMenu(IAutorizacijaServis autorizacijaServis, ILjubimacServis ljubimacServis, IRacunServis racunServis, IProdajniServisIzbor prodajniServis)
        {
            _autorizacijaServis = autorizacijaServis;
            _ljubimacServis = ljubimacServis;
            _racunServis = racunServis;
            _prodajniServis = prodajniServis;
        }

        public void Run()
        {
            while (true)
            {
                _trenutniKorisnik = Login();
                if (_trenutniKorisnik is null) return;

                PokaziOpcijeMenu();
            }
        }

        private Korisnik? Login()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== PET STORE ===");
                Console.WriteLine("Izlogovani ste iz sistema, molimo vas da se ulogujete.");
                Console.Write("> ");


                Console.Write("Username: ");
                string username = Console.ReadLine() ?? "";

                Console.Write("Password: ");
                string password = Console.ReadLine() ?? "";
                Console.WriteLine();

                Korisnik? user = _autorizacijaServis.Login(username, password);
                if (user != null) return user;

                Console.WriteLine("Pogresno korisnicko ime ili lozinka. Pritisnite bilo koje dugme da nastavite...");
                Console.ReadKey();
            }
        }

        private void PokaziOpcijeMenu()
        {
            if (_trenutniKorisnik is null) return;

            bool logout = false;

            while (!logout)
            {
                Console.Clear();
                Console.WriteLine("==================================== MENI ====================================");
                Console.WriteLine($"Prijavljeni korisnik: {_trenutniKorisnik.PunoIme}");
                Console.WriteLine($"Uloga: {_trenutniKorisnik.Uloga}");
                Console.WriteLine("-------------------------------------------------------------------------------");

                if (_trenutniKorisnik.Uloga == KorisnickaUloga.Menadzer)
                {
                    Console.WriteLine("1) Dodaj novog ljubimca (max 10)");
                    Console.WriteLine("2) Prikazi sve ljubimce (prodate + neprodate)");
                    Console.WriteLine("3) Prikazi sve fiskalne racune");
                    Console.WriteLine("0) Izloguj se");
                }
                else // Prodavac
                {
                    Console.WriteLine("1) Prikazi neprodate ljubimce");
                    Console.WriteLine("2) Prodaj ljubimca (izdaj fiskalni racun)");
                    Console.WriteLine("0) Izloguj se");
                }

                Console.Write("\nIzaberite opciju: ");
                string izbor = Console.ReadLine() ?? "";

                try
                {
                    if(_trenutniKorisnik.Uloga == KorisnickaUloga.Menadzer)
                    {
                        logout = MenadzerskiIzbor(izbor);
                    }
                    else
                    {
                        logout = ProdavackiIzbor(izbor);
                    }
                }catch(Exception ex)
                {
                    Console.WriteLine($"ERROR: {ex.Message}");
                    Console.WriteLine("Pritisnite bilo koje dugme da nastavite...");
                    Console.ReadKey();
                }

            }
        }

        private bool MenadzerskiIzbor(string izbor)
        {
            switch (izbor)
            {
                case "0":
                    return true;
                case "1":
                    DodajLjubimca();
                    return false;
                case "2":
                    IzlistajSveLjubimce();
                    return false;
                case "3":
                    IzlistajRacune();
                    return false;
                default:
                    Console.WriteLine("Nepoznata opcija. Pokusajte ponovo.");
                    Console.ReadKey();
                    return false;
            }
        }

        private bool ProdavackiIzbor(string izbor)
        {
            switch (izbor)
            {
                case "0":
                    return true;
                case "1":
                    IzlistajNeprodateLjubimce();
                    return false;
                case "2":
                    prodajLjubimca();
                    return false;
                default:
                    Console.WriteLine("Nepoznata opcija. Pokusajte ponovo.");
                    Console.ReadKey();
                    return false;
            }
        }

        private void DodajLjubimca()
        {
            Console.Clear();
            Console.WriteLine("=== DODAJ LJUBIMCA ===");

            Console.Write("Latinsko ime ljubimca: ");
            string latinskoIme = Console.ReadLine() ?? "";

            Console.Write("Ime Ljubimca: ");
            string ime = Console.ReadLine() ?? "";

            int brojTipa;

            do
            {
                
                Console.WriteLine("Tip: 0 = Sisar, 1 = Gmizavac, 2 = Glodar");
                Console.Write("Tip ljubimca: ");
                int.TryParse(Console.ReadLine(), out brojTipa);

                if (brojTipa < 0 || brojTipa > 2)
                {
                    Console.WriteLine("Greska! Tip ljubimca nije u navedenom rasponu. Poksajte ponovo.");
                }

            } while (brojTipa < 0 || brojTipa > 2);
            

            TipLjubimca tipLjubimca = (TipLjubimca)brojTipa;

            Console.Write("Prodajna cena ljubimca: ");
            decimal.TryParse(Console.ReadLine(), out decimal cenaLjubimca);

            Ljubimac ljubimac = new Ljubimac
            {
                LatinskiNaziv = latinskoIme,
                Ime = ime,
                Tip = tipLjubimca,
                ProdajnaCena = cenaLjubimca
            };

            _ljubimacServis.DodajLjubimca(ljubimac);

            Console.WriteLine("Ljubimac dodat. Pritisnite bilo koje dugme da nastavite...");
            Console.ReadKey();
        }

        private void IzlistajSveLjubimce()
        {
            Console.Clear();
            Console.WriteLine("=== SVI LJUBIMCI ===");

            List<Ljubimac> ljubimci = _ljubimacServis.VratiSve();
            if (ljubimci.Count == 0)
            {
                Console.WriteLine("Nema ljubimaca.");
                Console.ReadKey();
                return;
            }

            foreach (Ljubimac ljubimac in ljubimci)
            {
                Console.WriteLine($"{ljubimac.Id} | {ljubimac.Ime} | {ljubimac.LatinskiNaziv} | {ljubimac.Tip} | Cena={ljubimac.ProdajnaCena} | Prodat={ljubimac.Prodat}");
            }

            Console.WriteLine("Pritisnite bilo koje dugme da nastavite...");
            Console.ReadKey();
        }

        private void IzlistajNeprodateLjubimce()
        {
            Console.Clear();
            Console.WriteLine("=== NEPRODATI LJUBIMCI ===");

            List<Ljubimac> ljubimci = _ljubimacServis.VratiNeprodate();
            if (ljubimci.Count == 0)
            {
                Console.WriteLine("Nema ljubimaca.");
                Console.ReadKey();
                return;
            }

            foreach (Ljubimac ljubimac in ljubimci)
            {
                Console.WriteLine($"{ljubimac.Id} | {ljubimac.Ime} | {ljubimac.LatinskiNaziv} | {ljubimac.Tip} | Cena={ljubimac.ProdajnaCena} | Prodat={ljubimac.Prodat}");
            }

            Console.WriteLine("Pritisnite bilo koje dugme da nastavite...");
            Console.ReadKey();
        }

        private void IzlistajRacune()
        {
            Console.Clear();
            Console.WriteLine("=== SVI FISKALNI RACUNI ===");

            List<FiskalniRacun> racuni = _racunServis.VratiSve().OrderByDescending(racun => racun.VremeProdaje).ToList();
            if (racuni.Count == 0)
            {
                Console.WriteLine("Jos nema izdatih fiskalnih racuna.");
                Console.WriteLine("Pritisnite bilo koje dugme da nastavite...");
                Console.ReadKey();
                return;
            }

            foreach (FiskalniRacun racun in racuni)
            {
                Console.WriteLine($"{racun.Id} | {racun.ImeProdavca} | {racun.VremeProdaje:yyyy-MM-dd HH:mm:ss} | Ukupan Iznos={racun.UkupanIznos}");
            }

            Console.WriteLine("Pritisnite bilo koje dugme da nastavite...");
            Console.ReadKey();
        }

        private void prodajLjubimca()
        {
            if (_trenutniKorisnik is null) return;

            Console.Clear();
            Console.WriteLine("=== PRODAJA LJUBIMACA ===");

            List<Ljubimac> ljubimci = _ljubimacServis.VratiNeprodate();
            if (ljubimci.Count == 0)
            {
                Console.WriteLine("Nema ljubimaca za prodaju.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Ljubimci za prodaju:");
            foreach (Ljubimac ljubimac in ljubimci)
                Console.WriteLine($"{ljubimac.Id} | {ljubimac.Ime} | {ljubimac.Tip} | Cena={ljubimac.ProdajnaCena}");

            Console.WriteLine();
            Console.Write("Unesi ID ljubimca: ");
            string? idText = Console.ReadLine();

            if (!Guid.TryParse(idText, out Guid ljubimacId))
                throw new ArgumentException("Pogresan GUID.");

            IProdajaServis prodaja = _prodajniServis.Izaberi();
            FiskalniRacun racun = prodaja.ProdajLjubimca(ljubimacId, _trenutniKorisnik.PunoIme);

            Console.WriteLine();
            Console.WriteLine("=========== FISKALNI RACUN ===========");
            Console.WriteLine($"Racun ID: {racun.Id}");
            Console.WriteLine($"Prodavac: {racun.ImeProdavca}");
            Console.WriteLine($"Datum i Vreme: {racun.VremeProdaje:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Ukupno: {racun.UkupanIznos}");
            Console.WriteLine("======================================");
            Console.WriteLine("Pritisnite bilo koje dugme da nastavite...");
            Console.ReadKey();
        }
    }
}
