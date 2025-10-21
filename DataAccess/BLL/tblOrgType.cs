using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblOrgType")]
public partial class tblOrgType
{
    [Key]
    public long OrgTypeID { get; set; }

    [StringLength(50)]
    public string OrgTypeDesc { get; set; } = null!;
}
