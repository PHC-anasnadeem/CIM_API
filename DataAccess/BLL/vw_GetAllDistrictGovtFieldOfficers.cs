using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllDistrictGovtFieldOfficers
{
    public string? DataTitle { get; set; }

    public int PlanID { get; set; }

    public int PKID { get; set; }

    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [StringLength(50)]
    public string UserPassword { get; set; } = null!;

    [StringLength(50)]
    public string Designation { get; set; } = null!;

    [StringLength(255)]
    public string? District { get; set; }

    public bool? PlanStatus { get; set; }

    public bool? isState { get; set; }

    public bool? isActive { get; set; }

    public bool? isEdit { get; set; }

    public int? DistrictID { get; set; }

    public bool? isMobile { get; set; }

    [StringLength(50)]
    public string LoginID { get; set; } = null!;

    public string RoleName { get; set; } = null!;

    public int MobileRolePKID { get; set; }
}
