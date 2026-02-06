using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ILjubimacServis
    {
        List<Ljubimac> VratiSve();
        List<Ljubimac> VratiNeprodate();
        Ljubimac DodajLjubimca(Ljubimac ljubimac);
    }
}
