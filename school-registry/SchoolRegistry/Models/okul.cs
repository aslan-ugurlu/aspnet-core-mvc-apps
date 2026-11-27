using System.ComponentModel.DataAnnotations;

namespace SchoolRegistry.Models
{
    public class okul
    {
        [Key]
        public int Id { get; set; }
        public string? Okul_adi { get; set; }
        public string? Okul_kategorisi { get; set; }
        public string? Sehir { get; set; }
        public int Ogrenci_sayisi { get; set; }
    }
}
