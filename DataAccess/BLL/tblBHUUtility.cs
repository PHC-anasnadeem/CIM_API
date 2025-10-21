using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBHUUtility")]
public partial class tblBHUUtility
{
    [Key]
    public long BHUUtilityID { get; set; }

    public string BHUUtilityDesc { get; set; } = null!;
}
