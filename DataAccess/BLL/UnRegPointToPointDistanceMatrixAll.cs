using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("UnRegPointToPointDistanceMatrixAll")]
public partial class UnRegPointToPointDistanceMatrixAll
{
    public int? FinalID1 { get; set; }

    public int? FinalID2 { get; set; }

    public double? Distance { get; set; }
}
