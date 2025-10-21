using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("AQCSealingeportsWithFinalID")]
public partial class AQCSealingeportsWithFinalID
{
    [Column("Sr# No")]
    public double? Sr__No { get; set; }

    [Column("AQC File Number")]
    public double? AQC_File_Number { get; set; }

    [Column("Final ID")]
    public double? Final_ID { get; set; }

    [Column("Sealing Date", TypeName = "datetime")]
    public DateTime? Sealing_Date { get; set; }

    [Column("Received Date", TypeName = "datetime")]
    public DateTime? Received_Date { get; set; }

    [Column("Sealing officer")]
    [StringLength(255)]
    public string? Sealing_officer { get; set; }

    [StringLength(255)]
    public string? Designation { get; set; }

    [Column("Sealing By")]
    [StringLength(255)]
    public string? Sealing_By { get; set; }

    [Column("Functional & Closed Sealed")]
    [StringLength(255)]
    public string? Functional___Closed_Sealed { get; set; }

    [StringLength(255)]
    public string? District { get; set; }

    [Column("Quack Name")]
    [StringLength(255)]
    public string? Quack_Name { get; set; }

    [Column("Father Name")]
    [StringLength(255)]
    public string? Father_Name { get; set; }

    [Column("CNIC No")]
    [StringLength(255)]
    public string? CNIC_No { get; set; }

    [Column("Clinic Name")]
    [StringLength(255)]
    public string? Clinic_Name { get; set; }

    [Column("Clinic Address")]
    [StringLength(255)]
    public string? Clinic_Address { get; set; }

    [Column("R/O Address")]
    [StringLength(255)]
    public string? R_O_Address { get; set; }

    [Column("Mobile No")]
    [StringLength(255)]
    public string? Mobile_No { get; set; }

    [Column("Evidence Matrial")]
    public string? Evidence_Matrial { get; set; }
}
