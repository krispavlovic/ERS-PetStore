using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed class Korisnik
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string KorisnickoIme { get; init; } = string.Empty;
        public string Lozinka { get; init; } = string.Empty;
        public string Ime { get; init; } = string.Empty;
        public string Prezime { get; init; } = string.Empty;
        public KorisnickaUloga Uloga { get; init; }

        public string PunoIme => $"{Ime} {Prezime}".Trim();
    }
}
