using Moq;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Application.Interfaces;
using Domain.Enums;
using Application.Services;

namespace Tests.Services
{
    public class AutorizacijaServisTestovi
    {
        [Test]
        public void Login_DobriKredencijali_VratiKorisnika()
        {
            Mock<IKorisnikRepozitorijum> korisnici = new Mock<IKorisnikRepozitorijum>();
            Mock<ILogovanjeDogadjaja> logovanje = new Mock<ILogovanjeDogadjaja>();

            korisnici.Setup(x => x.NadjiPoKorisnickomImenu("prodavac"))
                .Returns(new Korisnik { KorisnickoIme = "prodavac", Lozinka = "prodavac123", Uloga = KorisnickaUloga.Prodavac });

            AutorizacijaServis autorizacija = new AutorizacijaServis(korisnici.Object, logovanje.Object);

            Korisnik? rezultat = autorizacija.Login("prodavac", "prodavac123");

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat!.Uloga, Is.EqualTo(KorisnickaUloga.Prodavac));
        }

        [Test]
        public void Login_LosiKredencijali_VratiNull()
        {
            Mock<IKorisnikRepozitorijum> korisnici = new Mock<IKorisnikRepozitorijum>();
            Mock<ILogovanjeDogadjaja> logovanje = new Mock<ILogovanjeDogadjaja>();

            korisnici.Setup(x => x.NadjiPoKorisnickomImenu("prodavac"))
                .Returns(new Korisnik { KorisnickoIme = "prodavac", Lozinka = "prodavac123", Uloga = KorisnickaUloga.Prodavac });

            AutorizacijaServis autorizacija = new AutorizacijaServis(korisnici.Object, logovanje.Object);

            Korisnik? rezultat = autorizacija.Login("prodavac", "pogresni_password");

            Assert.That(rezultat, Is.Null);
            logovanje.Verify(x => x.Loguj(TipEvidencije.WARNING, It.IsAny<string>()), Times.AtLeastOnce);
        }
    }
}
