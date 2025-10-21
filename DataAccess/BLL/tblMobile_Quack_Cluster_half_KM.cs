using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Index("district", "Tehsil", "IsCenteral", Name = "NonClusteredIndex-20180807-125923")]
public partial class tblMobile_Quack_Cluster_half_KM
{
    public int? FinalID { get; set; }

    public int? functional_sealed { get; set; }

    public int? Sealing_not_req { get; set; }

    public int? Closed_sealed { get; set; }

    public int? Not_visited { get; set; }

    public int? cluster_no { get; set; }

    [StringLength(255)]
    public string? district { get; set; }

    [StringLength(255)]
    public string? Tehsil { get; set; }

    public int? IsCenteral { get; set; }

    public int? total_quacks { get; set; }

    public int? Total_Visited { get; set; }

    public int? Nearby { get; set; }
}
