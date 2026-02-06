using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Options
{
    public sealed class CuvanjePodataka
    {
        public string FolderSaPodacima { get; set; } = "Podaci";
        public string KorisniciFajl { get; set; } = "korisnici.json";
        public string LjubimciFajl { get; set; } = "ljubimci.json";
        public string RacuniFajl { get; set; } = "racuni.json";
        public string LogovanjeFajl { get; set; } = "logs.log";
    }
}
