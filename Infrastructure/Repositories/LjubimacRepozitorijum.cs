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

        public void Dodaj(Ljubimac ljubimac) => ProcitajLjubimce().Add(ljubimac);

        public void Azuriraj(Ljubimac ljubimac)
        {
            List<Ljubimac> svi = ProcitajLjubimce();
            var index = svi.FindIndex(x => x.Id == ljubimac.Id);
            if (index >= 0) svi[index] = ljubimac;
        }

        public void Sacuvaj()
        {
            List<Ljubimac> svi = ProcitajLjubimce();
            _jsonFile.WriteList(_path, svi);
        }
    }
}
