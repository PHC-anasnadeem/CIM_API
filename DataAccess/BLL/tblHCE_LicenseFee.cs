using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCE_LicenseFee
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    public string? licenseType { get; set; }

    [StringLength(50)]
    public string? HCE_Category { get; set; }

    public int? beds_StartLimit { get; set; }

    public int? beds_EndLimit { get; set; }

    [StringLength(150)]
    public string? orgType { get; set; }

    public double? licenseFee { get; set; }

    [StringLength(150)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
