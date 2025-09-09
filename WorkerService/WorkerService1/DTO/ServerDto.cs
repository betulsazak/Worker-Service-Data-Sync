using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerService1.DTO
{

   
    public class ReportDto
    {
        public int query_ID { get; set; }
        public string RaporName { get; set; }
        public string ReportSql { get; set; }
    }

    public class ReportsResponseDto
    {
        public string CustomerName { get; set; }
        public List<ReportDto> Reports { get; set; }
    }



}
