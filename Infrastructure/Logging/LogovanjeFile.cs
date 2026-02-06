using Application.Interfaces;
using Domain.Enums;
using Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Logging
{
    public sealed class LogovanjeFile : ILogovanjeDogadjaja
    {
        private readonly string _logPath;

        public LogovanjeFile(CuvanjePodataka opcije)
        {
            Directory.CreateDirectory(opcije.FolderSaPodacima);
            _logPath = Path.Combine(opcije.FolderSaPodacima, opcije.LogovanjeFajl);
        }

        public void Loguj(TipEvidencije tip, string poruka)
        {
            string red = $"{tip} | {DateTime.Now:yyyy-MM-dd HH:mm:ss} | {poruka}";
            File.AppendAllLines(_logPath, new[] { red });
        }
    }
}
