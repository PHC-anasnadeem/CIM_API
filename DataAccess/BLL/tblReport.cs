using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblReport")]
public partial class tblReport
{
    [Key]
    public int PKReport { get; set; }

    public int? ReportCategory { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    public int? DisplayOrder { get; set; }

    public int? DefaultPageSize { get; set; }

    public string? Query { get; set; }

    public string? DisplayQuery { get; set; }

    public int? DetailReport { get; set; }

    public bool? HasChildren { get; set; }

    public bool? DataLimit { get; set; }
}
