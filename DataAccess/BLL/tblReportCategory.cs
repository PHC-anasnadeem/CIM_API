using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblReportCategory")]
public partial class tblReportCategory
{
    [Key]
    public int PKReportCategory { get; set; }

    public int? ParentReportCategory { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    public int? DisplayOrder { get; set; }
}
