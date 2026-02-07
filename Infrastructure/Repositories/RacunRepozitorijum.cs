using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Json;
using Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public sealed class RacunRepozitorijum : IRacunRepozitorijum
    {
        private readonly string _path;
        private readonly JsonFile _jsonFile;

        private List<FiskalniRacun>? _fiskalniRacuni;

        public RacunRepozitorijum(CuvanjePodataka opcije, JsonFile jsonFile)
        {
            _jsonFile = jsonFile;
            _path = Path.Combine(opcije.FolderSaPodacima, opcije.RacuniFajl);
        }

        private List<FiskalniRacun> ProcitajRacune()
        {
            if (_fiskalniRacuni is null) _fiskalniRacuni = _jsonFile.ReadList<FiskalniRacun>(_path);
            return _fiskalniRacuni;
        }

        public List<FiskalniRacun> VratiSve() => ProcitajRacune();

        public FiskalniRacun? VratiPoId(Guid id) => ProcitajRacune().FirstOrDefault(racun => racun.Id == id);

        public bool Dodaj(FiskalniRacun racun)
        {
            try
            {
                ProcitajRacune().Add(racun);
                return true;
            }catch
            {
                return false;
            }
            
        }

        public bool Azuriraj(FiskalniRacun racun)
        {
            try
            {
                List<FiskalniRacun> svi = ProcitajRacune();
                int index = svi.FindIndex(x => x.Id == racun.Id);
                if (index >= 0) svi[index] = racun;
                return true;
            }
            catch
            {
                return false;
            }
            
        }

        public bool Sacuvaj()
        {
            try
            {
                List<FiskalniRacun> svi = ProcitajRacune();
                _jsonFile.WriteList(_path, svi);
                return true;
            }
            catch
            {
                return false;
            }
            
        }
    }
}
