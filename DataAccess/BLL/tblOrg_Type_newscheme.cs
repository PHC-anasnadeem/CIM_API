using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblOrg_Type_newscheme
{
    public long PKOrgTypeID { get; set; }

    [StringLength(50)]
    public string OrgTypeDesc { get; set; } = null!;

    [StringLength(50)]
    public string OrgType_Code { get; set; } = null!;

    public int? FKPub_PvtID { get; set; }

    public bool? isActive { get; set; }

    public int? FKTeachingID { get; set; }
}
