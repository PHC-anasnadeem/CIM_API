using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetHCEPaymentsVerifiedByFinance
{
    [StringLength(50)]
    [Unicode(false)]
    public string? orgType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dataType { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? orgName { get; set; }

    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District { get; set; }

    public int? bedStrength { get; set; }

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
}
