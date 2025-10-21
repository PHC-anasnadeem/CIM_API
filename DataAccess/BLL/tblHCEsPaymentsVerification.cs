using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHCEsPaymentsVerification")]
[Index("recID", Name = "AK_recID", IsUnique = true)]
public partial class tblHCEsPaymentsVerification
{
    [Key]
    public int SNo { get; set; }

    public double recID { get; set; }

    public string? RegNo { get; set; }

    public string? OrganizationName { get; set; }

    public string? PaymentMehtod { get; set; }

    public string? InstrumentNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InstrumentDate { get; set; }

    public double? InstrumentAmount { get; set; }

    public string? Source { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VerifyDate { get; set; }

    public string? RequestedBy { get; set; }

    public string? Status { get; set; }

    public string? FinanceChecked { get; set; }

    public string? Comments { get; set; }

    public int? LatestRecord { get; set; }

    public string? Seq_Num { get; set; }
}
