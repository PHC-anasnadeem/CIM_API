using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllAQCDataForCOODashBoard
{
    [StringLength(20)]
    [Unicode(false)]
    public string TypeDesc { get; set; } = null!;

    public int? TotalSealed { get; set; }
}
