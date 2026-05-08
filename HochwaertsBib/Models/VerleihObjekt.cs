namespace HochwaertsBib.Models
{
    public class VerleihObjekt
    {
        public int ID { get; set; }
        public Buch? Buch { get; set; }
        public int BuchID { get; set; }
        public Zustand Zustand { get; set; }
        public Beschädigungsgrad Beschädigungsgrad { get; set; }
        public DateTime? Ausleihdatum { get; set; }
        public bool Mahung1 { get; set; }
        public bool Mahung2 { get; set; }
        public bool Mahung3 { get; set; }
    }
}
