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
        void Dodaj(T entity);
        void Azuriraj(T entity);
        void Sacuvaj();
    }
}
