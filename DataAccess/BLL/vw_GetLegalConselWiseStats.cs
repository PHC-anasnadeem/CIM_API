using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetLegalConselWiseStats
{
    [StringLength(500)]
    public string? CouncilorName { get; set; }

    public int? Total { get; set; }

    public int CouncilorID { get; set; }
}
