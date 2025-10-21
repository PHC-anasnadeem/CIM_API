using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblLicenseCOODashboard_OLD
{
    public int ID { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string KeyValue { get; set; } = null!;

    public int TotalRecord { get; set; }
}
