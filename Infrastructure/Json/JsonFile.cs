using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Json
{
    public sealed class JsonFile
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true
        };

        public List<T> ReadList<T>(string path)
        {
            if (!File.Exists(path)) return new List<T>();

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return new List<T>();

            List<T>? data = JsonSerializer.Deserialize<List<T>>(json, Options);
            return data ?? new List<T>();
        }

        public void WriteList<T>(string path, List<T> data)
        {
            string? dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

            string json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(path, json);
        }
    }
}
