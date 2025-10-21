using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileQuackCategory")]
public partial class tblMobileQuackCategory
{
    [Key]
    public int PKID { get; set; }

    public string QuackCatDesc { get; set; } = null!;
}
