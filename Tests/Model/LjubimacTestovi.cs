using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Tests.Model
{
    public class LjubimacTestovi
    {
        [Test]
        public void MarkirajProdato_TestirajPromenu()
        {
            Ljubimac ljubimac = new Ljubimac { Ime = "Dzoni", LatinskiNaziv = "Canis", ProdajnaCena = 15 };

            ljubimac.MarkirajProdato();

            Assert.That(ljubimac.Prodat, Is.True);
        }

        [Test]
        public void MarkirajProdato_DrugiPut_Greska()
        {
            Ljubimac ljubimac = new Ljubimac { Ime = "Dzoni", LatinskiNaziv = "Canis", ProdajnaCena = 15 };

            ljubimac.MarkirajProdato();

            Assert.Throws<InvalidOperationException>(() => ljubimac.MarkirajProdato());
        }
    }
}
