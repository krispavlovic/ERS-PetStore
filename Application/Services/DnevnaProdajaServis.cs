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
    public class DnevnaProdajaServis : IProdajaServis
    {
        private readonly ILjubimacRepozitorijum _ljubimacRepozitorijum;
        private readonly IRacunRepozitorijum _racunRepozitorijum;
        private readonly ILogovanjeDogadjaja _logovanjeDogadjaja;

        public DnevnaProdajaServis(ILjubimacRepozitorijum ljubimacRepozitorijum, IRacunRepozitorijum racunRepozitorijum, ILogovanjeDogadjaja logovanjeDogadjaja)
        {
            _ljubimacRepozitorijum = ljubimacRepozitorijum;
            _racunRepozitorijum = racunRepozitorijum;
            _logovanjeDogadjaja = logovanjeDogadjaja;
        }

        public FiskalniRacun ProdajLjubimca(Guid ljubimacId, string imeProdavca)
        {
            Ljubimac? ljubimac = _ljubimacRepozitorijum.VratiPoId(ljubimacId);
            if (ljubimac is null) throw new InvalidOperationException("Ljubimac nije pronadjen.");
            if (ljubimac.Prodat) throw new InvalidOperationException("Ljubimac je vec prodat.");

            ljubimac.MarkirajProdato();

            // -15% popust
            decimal total = ljubimac.ProdajnaCena * 0.85m;

            FiskalniRacun fiskalniRacun = new FiskalniRacun
            {
                ImeProdavca = imeProdavca,
                VremeProdaje = DateTime.Now,
                UkupanIznos = decimal.Round(total, 2)
            };

            _ljubimacRepozitorijum.Azuriraj(ljubimac);
            _racunRepozitorijum.Dodaj(fiskalniRacun);

            _ljubimacRepozitorijum.Sacuvaj();
            _racunRepozitorijum.Sacuvaj();

            _logovanjeDogadjaja.Loguj(TipEvidencije.INFO, $"DNEVNA PRODAJA: Prodat ljubimac '{ljubimac.Ime}' za {fiskalniRacun.UkupanIznos}, prodavac: {imeProdavca}");
            return fiskalniRacun;
        }
    }
}
