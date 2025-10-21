using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblComplaintCOODashboard")]
public partial class tblComplaintCOODashboard
{
    public int ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Attribute { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Sub_Attribute { get; set; }

    public int? Total_Record { get; set; }
}
