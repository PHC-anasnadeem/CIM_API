using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCTodayDailyReportForCOO")]
public partial class tblAQCTodayDailyReportForCOO
{
    public string? Title { get; set; }

    public int? Total { get; set; }

    [Key]
    public int PKID { get; set; }
}
