using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class VerifiedfromFinance_old
{
    [Column("Reg#No#")]
    [StringLength(255)]
    public string? Reg_No_ { get; set; }

    [StringLength(255)]
    public string? orgName { get; set; }

    public double? recID { get; set; }

    [Column("Payment Mehtod")]
    [StringLength(255)]
    public string? Payment_Mehtod { get; set; }

    [StringLength(255)]
    public string? instrumentNum { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? instrumentdate { get; set; }

    public double? instrumentamount { get; set; }

    [Column("Status conveyed by Finance Dept#")]
    [StringLength(255)]
    public string? Status_conveyed_by_Finance_Dept_ { get; set; }

    [Column("Reference Email")]
    [StringLength(255)]
    public string? Reference_Email { get; set; }
}
