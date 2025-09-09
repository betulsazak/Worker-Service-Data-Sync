// Data/ClientInfo.cs
using System.ComponentModel.DataAnnotations;
// Data/ClientInfo.cs
using System.ComponentModel.DataAnnotations;

namespace WorkerService1.Data
{
    public class ClientInfo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MusteriAdi { get; set; }

        [Required]
        public string TCKN { get; set; }

        public DateTime LastCheckedAt { get; set; }

        public int LastReportCount { get; set; }
    }
}