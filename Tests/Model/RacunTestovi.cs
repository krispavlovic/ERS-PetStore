using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Model
{
    public class RacunTestovi
    {
        [Test]
        public void Racun_NemaPrazanID()
        {
            FiskalniRacun racun = new FiskalniRacun { ImeProdavca = "Test", UkupanIznos = 12.50m };
            Assert.That(racun.Id, Is.Not.EqualTo(Guid.Empty));
        }
    }
}
