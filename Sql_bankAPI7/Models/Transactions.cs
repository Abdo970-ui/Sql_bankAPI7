using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sql_bankAPI7.Models
{
    [Table("tbl_Transactions")]
    public class Transactions
    {
        [Key]
        public long TR_ID { get; set; }
        public string? TR_Type { get; set; }
        public decimal TR_Amt { get; set; }
        public DateTime TR_Date { get; set; }
        public long AC_ID { get; set; }
        public string? TR_CrDrType { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? Ref_TranACC { get; set; }
        public int IsMailSend { get; set; }
        public int IsPdfGen { get; set; }
        public string? IsTranType { get; set; }
        public string? Remarks { get; set; }
    }
}
