using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCDailyReportForCOO")]
public partial class tblAQCDailyReportForCOO
{
    [StringLength(5)]
    [Unicode(false)]
    public string DistrictName { get; set; } = null!;

    public int? TotalFS { get; set; }

    public int? TotlCS { get; set; }

    public int? TotalNC { get; set; }

    public int? Total { get; set; }

    public int? FIRs { get; set; }

    [Key]
    public int PKID { get; set; }
}
