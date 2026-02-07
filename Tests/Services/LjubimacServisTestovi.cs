using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Services
{
    public class LjubimacServisTestovi
    {
        [Test]
        public void DodajLjubimca_KadaJePrepuno_Greska()
        {
            var ljubimacRepozitorijum = new Mock<ILjubimacRepozitorijum>();
            var logovanje = new Mock<ILogovanjeDogadjaja>();

            ljubimacRepozitorijum.Setup(x => x.IzbrojSve()).Returns(10);

            var ljubimacServis = new LjubimacServis(ljubimacRepozitorijum.Object, logovanje.Object);

            Assert.Throws<InvalidOperationException>(() =>
                ljubimacServis.DodajLjubimca(new Ljubimac { Ime = "Tedi", LatinskiNaziv = "Latinski", ProdajnaCena = 10.5m })
            );
        }

        [Test]
        public void DodajLjubimca_Uspesno_DodajISacuvaj()
        {
            var ljubimacRepozitorijum = new Mock<ILjubimacRepozitorijum>();
            var logovanje = new Mock<ILogovanjeDogadjaja>();

            ljubimacRepozitorijum.Setup(x => x.IzbrojSve()).Returns(0);

            var ljubimacServis = new LjubimacServis(ljubimacRepozitorijum.Object, logovanje.Object);

            ljubimacServis.DodajLjubimca(new Ljubimac { Ime = "Tedi", LatinskiNaziv = "Latinski", ProdajnaCena = 10.5m });

            ljubimacRepozitorijum.Verify(x => x.Dodaj(It.IsAny<Ljubimac>()), Times.Once);
            ljubimacRepozitorijum.Verify(x => x.Sacuvaj(), Times.Once);
        }
    }
}
