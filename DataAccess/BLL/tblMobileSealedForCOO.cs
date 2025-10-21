using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileSealedForCOO")]
public partial class tblMobileSealedForCOO
{
    [Key]
    public int PKID { get; set; }

    public string TypeDesc { get; set; } = null!;

    public int TotalSealed { get; set; }
}
