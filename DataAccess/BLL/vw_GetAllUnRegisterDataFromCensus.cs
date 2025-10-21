using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllUnRegisterDataFromCensus
{
    public int? Hcp_recID { get; set; }

    [StringLength(50)]
    public string? dataType { get; set; }

    [StringLength(4000)]
    public string? orgName { get; set; }

    [StringLength(25)]
    public string? orgType { get; set; }

    [StringLength(255)]
    public string? PersonName { get; set; }

    [StringLength(255)]
    public string? designation { get; set; }

    [StringLength(4000)]
    public string? Address { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string Province { get; set; } = null!;

    [StringLength(50)]
    public string? district { get; set; }

    [StringLength(50)]
    public string? tehsil { get; set; }

    [StringLength(15)]
    public string? ptclNumber { get; set; }

    public int? bedStrength { get; set; }

    [StringLength(25)]
    public string? registrationType { get; set; }

    [StringLength(255)]
    public string? registerationNumber { get; set; }

    [StringLength(23)]
    [Unicode(false)]
    public string InsertedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int isDeleted { get; set; }

    public int? DivisionID { get; set; }

    public int? uu_db_id { get; set; }

    [StringLength(23)]
    [Unicode(false)]
    public string Comment { get; set; } = null!;

    public int UnReg_Census { get; set; }

    public string? RegMapStatus { get; set; }

    [StringLength(23)]
    [Unicode(false)]
    public string RegType { get; set; } = null!;

    public string? STATUS { get; set; }

    [StringLength(255)]
    public string? phcRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType { get; set; }

    [StringLength(15)]
    public string? mobileNumber { get; set; }

    public string? regnos { get; set; }

    public int? final_id { get; set; }
}
