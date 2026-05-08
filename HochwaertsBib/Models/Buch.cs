using NuGet.Packaging.Signing;
using System.ComponentModel.DataAnnotations;

namespace HochwaertsBib.Models
{
    public class Buch
    {
        public int ID { get; set; }
        public string Titel { get; set; }
        public string Author { get; set; }
        public string? Klappentext { get; set; }
        public string? Inhalt { get; set; }
        public string ISBN { get; set; }

        [Range (0, 2026)]
        public int  Erscheinungsjahr {  get; set; } = DateTime.Now.Year;
    }
}
