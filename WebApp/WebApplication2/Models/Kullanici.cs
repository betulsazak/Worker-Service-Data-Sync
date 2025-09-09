using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required (ErrorMessage ="Kullanıcı Adı zorunlı.")]
        public string KullaniciAdi {  get; set; }

        [Required]
        public string SifreHash { get; set; }
    }
}
