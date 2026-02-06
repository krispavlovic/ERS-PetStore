using Domain.Entities;
using Domain.Enums;
using Infrastructure.Json;
using Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.TestPodaci
{
    public sealed class TestPodaci
    {
        private readonly CuvanjePodataka _opcije;
        private readonly JsonFile _jsonFile;

        public TestPodaci(CuvanjePodataka opcije, JsonFile jsonFile)
        {
            _opcije = opcije;
            _jsonFile = jsonFile;
        }

        public void DodajTestPodatkeAkoFale()
        {
            Directory.CreateDirectory(_opcije.FolderSaPodacima);

            string putanjaKorisnika = Path.Combine(_opcije.FolderSaPodacima, _opcije.KorisniciFajl);
            string putanjaLjubimaca = Path.Combine(_opcije.FolderSaPodacima, _opcije.LjubimciFajl);
            string putanjaRacuna = Path.Combine(_opcije.FolderSaPodacima, _opcije.RacuniFajl);

            if (!File.Exists(putanjaKorisnika))
            {
                List<Korisnik> korisnici = new List<Korisnik>
                {
                    new Korisnik { KorisnickoIme = "menadzer", Lozinka = "menadzer123", Ime = "Milos", Prezime = "Milosevic", Uloga = KorisnickaUloga.Menadzer },
                    new Korisnik { KorisnickoIme = "prodavac", Lozinka = "prodavac123", Ime = "Marko", Prezime = "Prodavko", Uloga = KorisnickaUloga.Prodavac }
                };
                _jsonFile.WriteList(putanjaKorisnika, korisnici);
            }

            if (!File.Exists(putanjaLjubimaca))
            {
                List<Ljubimac> ljubimci = new List<Ljubimac>
                {
                    new Ljubimac { Ime="Fifi", LatinskiNaziv="Fifi_Na_Latinskom", ProdajnaCena=120, Tip=TipLjubimca.Sisar, Prodat=false },
                    new Ljubimac { Ime="Fleki", LatinskiNaziv="Flekibubu", ProdajnaCena=150, Tip=TipLjubimca.Gmizavac, Prodat=true },
                    new Ljubimac { Ime="Cvrcko", LatinskiNaziv="Cricetinae", ProdajnaCena=70, Tip=TipLjubimca.Glodar, Prodat=false },
                    new Ljubimac { Ime="Dzeki", LatinskiNaziv="Pas", ProdajnaCena=20, Tip=TipLjubimca.Sisar, Prodat=false },
                };
                _jsonFile.WriteList(putanjaLjubimaca, ljubimci);
            }

            if (!File.Exists(putanjaRacuna))
            {
                _jsonFile.WriteList(putanjaRacuna, new List<FiskalniRacun>());
            }
        }
    }
}
