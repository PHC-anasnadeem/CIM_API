using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllRoleWiseUser
{
    public int PKID { get; set; }

    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [StringLength(50)]
    public string UserPassword { get; set; } = null!;

    [StringLength(50)]
    public string LoginID { get; set; } = null!;

    [StringLength(50)]
    public string Department { get; set; } = null!;

    [StringLength(50)]
    public string Designation { get; set; } = null!;

    [StringLength(50)]
    public string ContactNo { get; set; } = null!;

    public bool isActive { get; set; }

    public bool isEdit { get; set; }

    public bool isState { get; set; }

    public bool? isMobile { get; set; }

    public bool? isWeb { get; set; }

    public int MobileRolePKID { get; set; }

    public string RoleName { get; set; } = null!;

    public int RoleAccess { get; set; }

    public bool? isReadOnly { get; set; }
}
