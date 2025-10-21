using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tbl_HCETraining_temp
{
    [StringLength(50)]
    [Unicode(false)]
    public string? datatype { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? orgname { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PersonName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcregistrationnumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicenseNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcProvisionalLicensedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType { get; set; }

    public bool? isRegCertLetterSent { get; set; }

    public bool? isRegCertIssued { get; set; }

    public string Facilitators { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    [StringLength(50)]
    public string? TrainingCategoryName { get; set; }
}
