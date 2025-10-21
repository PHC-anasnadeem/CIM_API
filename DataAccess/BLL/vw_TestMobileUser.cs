using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_TestMobileUser
{
    [StringLength(50)]
    public string UserName { get; set; } = null!;

    public int FinalID { get; set; }

    public int? ActionType { get; set; }

    public string? TypeDesc { get; set; }

    public int? SubActionType { get; set; }

    public string? CategoryDesc { get; set; }

    public string? VisitedDate { get; set; }
}
