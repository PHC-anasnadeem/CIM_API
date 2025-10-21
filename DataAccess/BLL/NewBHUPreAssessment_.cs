using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("NewBHUPreAssessment$")]
public partial class NewBHUPreAssessment_
{
    [Column("SR# #")]
    public double? SR___ { get; set; }

    [Column("Reg No")]
    [StringLength(255)]
    public string? Reg_No { get; set; }

    [Column("TRG Type")]
    [StringLength(255)]
    public string? TRG_Type { get; set; }

    [StringLength(255)]
    public string? Organization { get; set; }

    [StringLength(255)]
    public string? Speciality { get; set; }

    [StringLength(255)]
    public string? Designation { get; set; }

    [StringLength(255)]
    public string? District { get; set; }

    [StringLength(255)]
    public string? Area { get; set; }

    [Column("Contact Number")]
    [StringLength(255)]
    public string? Contact_Number { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [Column("CNIC No#")]
    [StringLength(255)]
    public string? CNIC_No_ { get; set; }

    [Column("Email Address")]
    [StringLength(255)]
    public string? Email_Address { get; set; }

    [StringLength(255)]
    public string? Status { get; set; }

    [StringLength(255)]
    public string? Qualification { get; set; }

    [StringLength(255)]
    public string? Experience { get; set; }

    [StringLength(255)]
    public string? Venue { get; set; }

    [Column("Inspection Status")]
    [StringLength(255)]
    public string? Inspection_Status { get; set; }

    [Column("Inspection Date")]
    [StringLength(255)]
    public string? Inspection_Date { get; set; }

    [Column("Inspection Date1", TypeName = "datetime")]
    public DateTime? Inspection_Date1 { get; set; }

    [StringLength(255)]
    public string? Team { get; set; }

    [StringLength(255)]
    public string? F21 { get; set; }

    [StringLength(255)]
    public string? F22 { get; set; }

    [StringLength(255)]
    public string? F23 { get; set; }
}
