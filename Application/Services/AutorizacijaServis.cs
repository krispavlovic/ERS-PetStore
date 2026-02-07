using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public sealed class AutorizacijaServis : IAutorizacijaServis
    {
        private readonly IKorisnikRepozitorijum _korisnikRepozitorijum;
        private readonly ILogovanjeDogadjaja _logovanjeDogadjaja;

        public AutorizacijaServis(IKorisnikRepozitorijum korisnikRepozitorijum, ILogovanjeDogadjaja logovanjeDogadjaja)
        {
            _korisnikRepozitorijum = korisnikRepozitorijum;
            _logovanjeDogadjaja = logovanjeDogadjaja;
        }

        public Korisnik? Login(string username, string password)
        {
            if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                _logovanjeDogadjaja.Loguj(TipEvidencije.WARNING, "Pokusano logovanje sa praznim korisnickim imenom ili lozinkom.");
                return null;
            }

            Korisnik? korisnik = _korisnikRepozitorijum.NadjiPoKorisnickomImenu(username);
            if (korisnik is null || korisnik.Lozinka != password)
            {
                _logovanjeDogadjaja.Loguj(TipEvidencije.WARNING, $"Neuspesno logovanje za korisnika {username}.");
                return null;
            }

            _logovanjeDogadjaja.Loguj(TipEvidencije.INFO, $"Korisnik '{username}' se uspesno ulogovao kao {korisnik.Uloga}.");
            return korisnik;
        }
    }
}
