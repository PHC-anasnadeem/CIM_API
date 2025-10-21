using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblImportDistrictGovtData")]
public partial class tblImportDistrictGovtData
{
    [Column("Sr# No")]
    public double? Sr__No { get; set; }

    [Column("AQC No")]
    public double? AQC_No { get; set; }

    [Column("Final ID")]
    public double? Final_ID { get; set; }

    [Column("Sealing Date", TypeName = "datetime")]
    public DateTime? Sealing_Date { get; set; }

    [Column("Received Date", TypeName = "datetime")]
    public DateTime? Received_Date { get; set; }

    [Column("Sealing officer")]
    public string? Sealing_officer { get; set; }

    public string? Designation { get; set; }

    [Column("Sealing By")]
    public string? Sealing_By { get; set; }

    [Column("Functional & Closed Sealed")]
    public string? Functional___Closed_Sealed { get; set; }

    public string? District { get; set; }

    [Column("Quack Name")]
    public string? Quack_Name { get; set; }

    [Column("Father Name")]
    public string? Father_Name { get; set; }

    [Column("CNIC No")]
    public string? CNIC_No { get; set; }

    [Column("Clinic Name")]
    public string? Clinic_Name { get; set; }

    [Column("Clinic Address")]
    public string? Clinic_Address { get; set; }

    [Column("R/O Address")]
    public string? R_O_Address { get; set; }

    [Column("Mobile No")]
    public string? Mobile_No { get; set; }

    [Column("Evidence Matrial")]
    public string? Evidence_Matrial { get; set; }
}
