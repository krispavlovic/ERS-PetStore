using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public sealed class ProdajniServisIzbor : IProdajniServisIzbor
    {
        private readonly DnevnaProdajaServis _dnevnaProdaja;
        private readonly NocnaProdajaServis _nocnaProdaja;

        public ProdajniServisIzbor(DnevnaProdajaServis dnevnaProdaja, NocnaProdajaServis nocnaProdaja)
        {
            _dnevnaProdaja = dnevnaProdaja;
            _nocnaProdaja = nocnaProdaja;
        }

        public IProdajaServis Izaberi()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;

            TimeSpan pocetakPrveSmene = new TimeSpan(8, 0, 0);
            TimeSpan medjusmena = new TimeSpan(16, 0, 0);
            TimeSpan krajDrugeSmene = new TimeSpan(22, 0, 0);

            if (now >= pocetakPrveSmene && now < medjusmena) return _dnevnaProdaja;
            if (now >= medjusmena && now < krajDrugeSmene) return _nocnaProdaja;

            // Ako je van radnog vremena nek bude nocna smena
            return _nocnaProdaja;
        }
    }
}
