using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblReportsURL")]
public partial class tblReportsURL
{
    [Key]
    public int Id { get; set; }

    public string URL { get; set; } = null!;

    public int? ReportType { get; set; }

    [StringLength(50)]
    public string? ReportTypeDesc { get; set; }

    public string? BaseURL { get; set; }
}
