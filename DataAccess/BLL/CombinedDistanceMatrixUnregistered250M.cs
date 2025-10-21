using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class CombinedDistanceMatrixUnregistered250M
{
    public int? FinalID1 { get; set; }

    public int? FinalID2 { get; set; }

    public double? Distance { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? P2action { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? P2subaction { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? P2Type { get; set; }
}
