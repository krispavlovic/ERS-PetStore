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
    public sealed class LjubimacServis : ILjubimacServis
    {
        private const int MaksimalnoLjubimaca = 10;

        private readonly ILjubimacRepozitorijum _ljubimacRepozitorijum;
        private readonly ILogovanjeDogadjaja _logovanjeDogadjaja;

        public LjubimacServis(ILjubimacRepozitorijum ljubimacRepozitorijum, ILogovanjeDogadjaja logovanjeDogadjaja)
        {
            _ljubimacRepozitorijum = ljubimacRepozitorijum;
            _logovanjeDogadjaja = logovanjeDogadjaja;
        }

        public List<Ljubimac> VratiSve() => _ljubimacRepozitorijum.VratiSve();
        public List<Ljubimac> VratiNeprodate() => _ljubimacRepozitorijum.VratiNeprodate();

        public Ljubimac DodajLjubimca(Ljubimac ljubimac)
        {
            int brojLjubimaca = _ljubimacRepozitorijum.IzbrojSve();
            if(brojLjubimaca >= MaksimalnoLjubimaca)
            {
                _logovanjeDogadjaja.Loguj(TipEvidencije.ERROR, "Pokusano dodavanje vise ljubimaca od maksimalnog dozvoljenog broja (10).");
                throw new InvalidOperationException("Maksimalan broj ljubimaca u prodavnici dostignut (10).");
            }

            if(ljubimac.ProdajnaCena <= 0)
            {
                _logovanjeDogadjaja.Loguj(TipEvidencije.ERROR, "Pokusano dodavanje ljubimca sa nemogucom cenom.");
                throw new ArgumentException("Cena ljubimca mora biti veca od 0");
            }

            _ljubimacRepozitorijum.Dodaj(ljubimac);
            _ljubimacRepozitorijum.Sacuvaj();

            _logovanjeDogadjaja.Loguj(TipEvidencije.INFO, $"Dodat ljubimac '{ljubimac.Ime}' ({ljubimac.LatinskiNaziv}).");
            return ljubimac;
        }
    }
}
