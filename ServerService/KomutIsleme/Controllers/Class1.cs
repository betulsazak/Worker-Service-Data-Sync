using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ortakLibrary
{

    //LAPTOP-L1JB1JK2\SQLSERVERR

    [Table("Logo_Info")]
    public class LogoInfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("cus_ID")]
        public int cus_ID { get; set; }

        [Column("cus_Name")]
        public string CusName { get; set; }

        [Required]
        [Column("TCVKN")]
        public string TCVKN { get; set; }

        public ICollection<query_table> Reports { get; set; }
    }

   
    [Table("query_table")]
    public class query_table
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("query_ID")]
        public int query_ID { get; set; }

        [Column("RaporName")]
        public string RaporName { get; set; }

        [Column("ReportSql", TypeName = "NVARCHAR(MAX)")]
        public string ReportSql { get; set; }

        public ICollection<LogoInfo> Customers { get; set; }
    }


}
