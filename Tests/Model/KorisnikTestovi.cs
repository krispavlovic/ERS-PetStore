using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;
using NUnit.Framework;

namespace Tests.Model
{
    public class KorisnikTestovi
    {
        [Test]
        public void PunoIme_KombinujeImeIPrezime()
        {
            Korisnik korisnik = new Korisnik { Ime = "Marko", Prezime = "Stanisic", Uloga = KorisnickaUloga.Prodavac };

            Assert.That(korisnik.PunoIme, Is.EqualTo("Marko Stanisic"));
        }
    }
}
