using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblProvisionalApplicationTransaction")]
public partial class tblProvisionalApplicationTransaction
{
    [Key]
    public int Transaction_ID { get; set; }

    public int Hec_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? App_Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Transaction_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TransactionBy { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Comments { get; set; }

    public int? registration_recID { get; set; }
}
