using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Json;
using Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public sealed class KorisnikRepozitorijum : IKorisnikRepozitorijum
    {
        private readonly string _path;
        private readonly JsonFile _jsonFile;

        private List<Korisnik>? _korisnici;

        public KorisnikRepozitorijum(CuvanjePodataka opcije, JsonFile jsonFile)
        {
            _jsonFile = jsonFile;
            _path = Path.Combine(opcije.FolderSaPodacima, opcije.KorisniciFajl);
        }

        public List<Korisnik> ProcitajKorisnike()
        {
            if (_korisnici is null) _korisnici = _jsonFile.ReadList<Korisnik>(_path);
            return _korisnici;
        }

        public List<Korisnik> VratiSve() => ProcitajKorisnike();

        public Korisnik? VratiPoId(Guid id) => ProcitajKorisnike().FirstOrDefault(x => x.Id == id);

        public Korisnik? NadjiPoKorisnickomImenu(string username)
        {
            Korisnik? test = ProcitajKorisnike().FirstOrDefault(x => x.KorisnickoIme.ToUpper().Equals(username.ToUpper()));
            return ProcitajKorisnike().FirstOrDefault(x => x.KorisnickoIme.ToUpper().Equals(username.ToUpper()));
        }

        public bool Dodaj(Korisnik korisnik) {
            try{
                ProcitajKorisnike().Add(korisnik);
                return true;
            }catch{
                return false;
            }
        }

        public bool Azuriraj(Korisnik korisnik)
        {
            try
            {
                List<Korisnik> svi = ProcitajKorisnike();

                int index = svi.FindIndex(x => x.Id == korisnik.Id);
                if (index >= 0) svi[index] = korisnik;
                return true;
            }
            catch
            {
                return false;
            }
            
        }

        public bool Sacuvaj()
        {
            try
            {
                List<Korisnik> svi = ProcitajKorisnike();
                _jsonFile.WriteList(_path, svi);
                return true;
            }
            catch
            {
                return false;
            }
            
        }
    }
}
