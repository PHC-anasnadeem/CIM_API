using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("ActivityLog")]
public partial class ActivityLog
{
    [Key]
    public long ActivityID { get; set; }

    [StringLength(50)]
    public string DepartmentName { get; set; } = null!;

    [StringLength(50)]
    public string ReportingPersonName { get; set; } = null!;

    public string Issue { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; }

    [StringLength(50)]
    public string? IssueResolvedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ResolvedDate { get; set; }
}
