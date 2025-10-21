using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblStatusOfComplaint
{
    [Key]
    public long PKStatusComplaintID { get; set; }

    [StringLength(150)]
    public string StatusComplaintDesc { get; set; } = null!;

    public string StatusConditions { get; set; } = null!;
}
