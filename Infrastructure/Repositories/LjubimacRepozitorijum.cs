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
    public sealed class LjubimacRepozitorijum : ILjubimacRepozitorijum
    {
        private readonly string _path;
        private readonly JsonFile _jsonFile;

        private List<Ljubimac> _ljubimci;

        public LjubimacRepozitorijum(CuvanjePodataka opcije, JsonFile jsonFile)
        {
            _jsonFile = jsonFile;
            _path = Path.Combine(opcije.FolderSaPodacima, opcije.LjubimciFajl);
        }

        private List<Ljubimac> ProcitajLjubimce()
        {
            if (_ljubimci is null) _ljubimci = _jsonFile.ReadList<Ljubimac>(_path);
            return _ljubimci;
        }

        public int IzbrojSve() => ProcitajLjubimce().Count;

        public List<Ljubimac> VratiSve() => ProcitajLjubimce();

        public List<Ljubimac> VratiNeprodate() => ProcitajLjubimce().Where(ljubimac => !ljubimac.Prodat).ToList();

        public Ljubimac? VratiPoId(Guid id) => ProcitajLjubimce().FirstOrDefault(ljubimac => ljubimac.Id == id);

        public bool Dodaj(Ljubimac ljubimac)
        {
            try
            {
                ProcitajLjubimce().Add(ljubimac);
                return true;
            }
            catch
            {
                return false;
            }
            
        }

        public bool Azuriraj(Ljubimac ljubimac)
        {
            try
            {
                List<Ljubimac> svi = ProcitajLjubimce();
                int index = svi.FindIndex(x => x.Id == ljubimac.Id);
                if (index >= 0) svi[index] = ljubimac;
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
                List<Ljubimac> svi = ProcitajLjubimce();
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
