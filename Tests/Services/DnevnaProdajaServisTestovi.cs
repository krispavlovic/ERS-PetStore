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
    public class DnevnaProdajaServisTestovi
    {

        [Test]
        public void ProdajLjubimca_DnevnaSmena_SnizenjeCene()
        {
            Ljubimac ljubimac = new Ljubimac { Ime = "Tedi", LatinskiNaziv = "Latinski", ProdajnaCena = 100m };

            Mock<ILjubimacRepozitorijum> ljubimacRepozitorijum = new Mock<ILjubimacRepozitorijum>();
            Mock<IRacunRepozitorijum> racunRepozitorijum = new Mock<IRacunRepozitorijum>();
            Mock<ILogovanjeDogadjaja> logovanje = new Mock<ILogovanjeDogadjaja>();

            ljubimacRepozitorijum.Setup(x => x.VratiPoId(ljubimac.Id)).Returns(ljubimac);

            DnevnaProdajaServis dnevnaProdajaServis = new DnevnaProdajaServis(ljubimacRepozitorijum.Object, racunRepozitorijum.Object, logovanje.Object);

            FiskalniRacun racun = dnevnaProdajaServis.ProdajLjubimca(ljubimac.Id, "Ime Prodavca");

            Assert.That(racun.UkupanIznos, Is.EqualTo(85m));
            Assert.That(ljubimac.Prodat, Is.True);

            ljubimacRepozitorijum.Verify(x => x.Azuriraj(It.IsAny<Ljubimac>()), Times.Once);
            racunRepozitorijum.Verify(x => x.Dodaj(It.IsAny<FiskalniRacun>()), Times.Once);
            
            ljubimacRepozitorijum.Verify(x => x.Sacuvaj(), Times.Once);
            racunRepozitorijum.Verify(x => x.Sacuvaj(), Times.Once);
        }
    }
}
