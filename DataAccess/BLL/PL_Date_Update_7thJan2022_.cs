using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class PL_Date_Update_7thJan2022_
{
    [StringLength(10)]
    [Unicode(false)]
    public string phcProvisionalLicensedDate { get; set; } = null!;

    [StringLength(7)]
    [Unicode(false)]
    public string phcregistrationnumber { get; set; } = null!;
}
