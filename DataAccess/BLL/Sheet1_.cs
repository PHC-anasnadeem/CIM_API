using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("Sheet1$")]
public partial class Sheet1_
{
    [Column("Reg# No")]
    [StringLength(255)]
    public string? Reg__No { get; set; }

    [Column("Organization Name")]
    [StringLength(255)]
    public string? Organization_Name { get; set; }

    public double? recid { get; set; }

    [Column("Payment Mehtod")]
    [StringLength(255)]
    public string? Payment_Mehtod { get; set; }

    [Column("Instrument No#")]
    public double? Instrument_No_ { get; set; }

    [Column("Instrument Date", TypeName = "datetime")]
    public DateTime? Instrument_Date { get; set; }

    [Column("Instrument Amount")]
    public double? Instrument_Amount { get; set; }
}
