using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IRepozitorijum<T>
    {
        List<T> VratiSve();
        T? VratiPoId(Guid id);
        bool Dodaj(T entity);
        bool Azuriraj(T entity);
        bool Sacuvaj();
    }
}
