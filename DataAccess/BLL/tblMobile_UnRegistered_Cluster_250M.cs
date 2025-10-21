using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblMobile_UnRegistered_Cluster_250M
{
    public int? FinalID { get; set; }

    public int? Registration_not_required { get; set; }

    public int? Sealing_not_req { get; set; }

    public int? Found_Ligitimate { get; set; }

    public int? Mark_Quack { get; set; }

    public int? Other { get; set; }

    public int? Not_visited { get; set; }

    public int? cluster_no { get; set; }

    [StringLength(100)]
    public string? district { get; set; }

    [StringLength(100)]
    public string? Tehsil { get; set; }

    public int? IsCenteral { get; set; }

    public int? total_unregistered { get; set; }

    public int? Total_Visited { get; set; }

    public int? Nearby { get; set; }
}
