using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblLicenseCOODashboard")]
public partial class tblLicenseCOODashboard
{
    [Key]
    public int ID { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string KeyValue { get; set; } = null!;

    public int TotalRecord { get; set; }
}
