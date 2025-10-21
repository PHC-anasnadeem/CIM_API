using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("CombinedDistanceMatrix")]
[Index("distance", Name = "INDEXDISTANCE")]
[Index("FinalID2", Name = "INDEXPOINT2")]
public partial class CombinedDistanceMatrix
{
    public int? FinalID1 { get; set; }

    public int? FinalID2 { get; set; }

    public double? distance { get; set; }

    public int? isActive { get; set; }
}
