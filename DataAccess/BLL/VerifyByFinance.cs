using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("VerifyByFinance")]
public partial class VerifyByFinance
{
    [Column("R-No")]
    [StringLength(255)]
    public string? R_No { get; set; }

    [Column("IT Ref No.")]
    public double? IT_Ref_No_ { get; set; }

    [Column("HCE Name")]
    [StringLength(255)]
    public string? HCE_Name { get; set; }

    [Column("Instrument Date", TypeName = "datetime")]
    public DateTime? Instrument_Date { get; set; }

    [Column("Instrument Number")]
    [StringLength(255)]
    public string? Instrument_Number { get; set; }

    public double? Amount { get; set; }

    [Column("Email Status")]
    [StringLength(255)]
    public string? Email_Status { get; set; }

    [Column("Verified by Finance yes/No)")]
    [StringLength(255)]
    public string? Verified_by_Finance_yes_No_ { get; set; }

    [Column("Remarks / Reason for not verification")]
    [StringLength(255)]
    public string? Remarks___Reason_for_not_verification { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }
}
