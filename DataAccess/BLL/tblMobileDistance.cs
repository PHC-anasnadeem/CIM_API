using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileDistance")]
public partial class tblMobileDistance
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string? DistanceDesc { get; set; }
}
