using System;

namespace PolisCerimeSistemi.Models
{
    public class Cerime
    {
        public int Id { get; set; }
        public string AvtoNomre { get; set; }
        public string SurucuAd { get; set; }
        public string SurucuSoyad { get; set; }
        public string QaydaPozuntusu { get; set; }
        public int Mebleq { get; set; }
        public DateTime Tarix { get; set; } = DateTime.Now;
        public bool Odenilib { get; set; }
    }
}
