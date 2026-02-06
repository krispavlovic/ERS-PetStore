using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed class FiskalniRacun
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string ImeProdavca { get; init; } = string.Empty;
        public DateTime VremeProdaje { get; init; } = DateTime.Now;
        public decimal UkupanIznos { get; init; }
    }
}
