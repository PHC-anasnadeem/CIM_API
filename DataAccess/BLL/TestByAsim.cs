using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("TestByAsim")]
public partial class TestByAsim
{
    [StringLength(255)]
    public string? RegNo { get; set; }

    [StringLength(255)]
    public string? OrganizationName { get; set; }

    public double? recid { get; set; }

    [StringLength(255)]
    public string? PaymentMehtod { get; set; }

    [StringLength(255)]
    public string? InstrumentNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InstrumentDate { get; set; }

    public double? InstrumentAmount { get; set; }
}
