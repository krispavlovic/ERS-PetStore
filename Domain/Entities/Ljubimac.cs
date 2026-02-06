using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed class Ljubimac
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string LatinskiNaziv { get; init; } = string.Empty;
        public string Ime { get; set; } = string.Empty;
        public TipLjubimca Tip { get; set; }
        public decimal ProdajnaCena { get; set; }
        public bool Prodat { get; set; }

        public void MarkirajProdato()
        {
            if (Prodat) throw new InvalidOperationException("Ljubimac je vec prodat.");
            Prodat = true;
        }
    }
}
