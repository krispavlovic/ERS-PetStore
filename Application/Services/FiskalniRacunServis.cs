using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public sealed class FiskalniRacunServis : IRacunServis
    {
        private readonly IRacunRepozitorijum _racunRepozitorijum;

        public FiskalniRacunServis(IRacunRepozitorijum racunRepozitorijum)
        {
            _racunRepozitorijum = racunRepozitorijum;
        }

        public List<FiskalniRacun> VratiSve() => _racunRepozitorijum.VratiSve();
    }
}
