using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblOrg_Type_backup
{
    public long OrgType_ID { get; set; }

    [StringLength(50)]
    public string OrgType_Name { get; set; } = null!;

    [StringLength(50)]
    public string OrgType_Code { get; set; } = null!;

    public bool? isPublic_Private { get; set; }

    public bool? isActive { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Teach_Type { get; set; }
}
