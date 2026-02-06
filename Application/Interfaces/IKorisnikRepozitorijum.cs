using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IKorisnikRepozitorijum : IRepozitorijum<Korisnik>
    {
        Korisnik? NadjiPoKorisnickomImenu(string username);
    }
}
