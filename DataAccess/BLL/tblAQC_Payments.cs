using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblAQC_Payments
{
    public int recID { get; set; }

    public int? aqc_recID { get; set; }

    [StringLength(100)]
    public string? paymentMethod { get; set; }

    [StringLength(100)]
    public string? instrumentNum { get; set; }

    public double? instrumentAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? instrumentDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? bankName { get; set; }

    [StringLength(250)]
    public string? bankBranch { get; set; }

    public double? paymentRequired { get; set; }

    public bool? isERPintegrated { get; set; }

    [StringLength(150)]
    public string? invoiceNum { get; set; }

    [StringLength(50)]
    public string? invoiceStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public double? exceed_shortageAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Tehsil { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? Comments { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Reason { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isVerified { get; set; }
}
