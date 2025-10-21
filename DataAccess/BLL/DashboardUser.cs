using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("DashboardUser")]
public partial class DashboardUser
{
    [Key]
    public long UserID { get; set; }

    public string UserName { get; set; } = null!;

    public string LoginName { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public long DepartmentID { get; set; }
}
