using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KomutIsleme.Controllers
{
    public static class DTO
    {
        public class ReportDto
        {
            public int query_ID { get; set; }

            public string RaporName { get; set; }

            public string ReportSql { get; set; }
        }

        
        public class CustomerWithReportsDto
        {
            public int cus_ID { get; set; }
            public string CusName { get; set; }
            public string TCVKN { get; set; }
            public ICollection<ReportDto> Reports { get; set; }
        }

        public class CustomerDto
        {
            public int cus_ID { get; set; }
            public string CusName { get; set; }
            public string TCVKN { get; set; }
        }

        public class CustomerReportAssignmentDto
        {
            public int cus_ID { get; set; }

            public int query_ID { get; set; }


        }

        public class  LookupDto
        {
            public int Value { get; set; }
            public string Text { get; set; }
        }


        public class CustomerCreateDto
        {
            public string CusName { get; set; }
            public string TCVKN { get; set; }
        }

        public class CustomerUpdateDto
        {
            public string CusName { get; set; }
            public string TCVKN { get; set; }
        }

        public class ReportCreateDto
        {
            
            public string RaporName { get; set; }
            public ICollection<int>? CustomerIds { get; set; } 
        }

        public class ReportUpdateDto
        {
            
            public string RaporName { get; set; }
            public ICollection<int>? CustomerIds { get; set; } 
        }


        // --- YENİ EKLENEN DTO'LAR ---

        // İstemcinin sunucuya TCKN gönderirken kullanacağı model
        public class TcknRequestDto
        {
            [Required(ErrorMessage = "TCVKN alanı boş bırakılamaz.")]
            public string TCVKN { get; set; }
        }

        // Sunucunun istemciye rapor listesini dönerken kullanacağı model
        public class ReportsResponseDto
        {
            public string CustomerName { get; set; }
            public List<ReportDto> Reports { get; set; }
        }



    }
}