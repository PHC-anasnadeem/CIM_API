using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCDisposalReport")]
public partial class tblAQCDisposalReport
{
    [Key]
    public int ID { get; set; }

    public int WeeklyCount { get; set; }

    public int MonthlyCount { get; set; }

    public int OverAllCount { get; set; }

    [StringLength(50)]
    public string? ReportDisposal { get; set; }
}
