using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class PWS_5863
{
    public int FinalID { get; set; }

    public string? CategoryDesc { get; set; }

    public string? ReportingStatusDesc { get; set; }

    [StringLength(50)]
    public string? division { get; set; }

    public int? ActionType { get; set; }

    public int? SubActionType { get; set; }
}
