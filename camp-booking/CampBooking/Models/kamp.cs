using System.ComponentModel.DataAnnotations;

namespace CampBooking.Models
{
    public class kamp
    {
        [Key]
        public int ID { get; set; }
        public string? Kamp_adi { get; set; }
        public int Kisi_Sayisi { get; set; }
        public float Ucret {  get; set; }
    }
}
