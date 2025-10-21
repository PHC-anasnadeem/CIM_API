using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileQuackSubCategory")]
public partial class tblMobileQuackSubCategory
{
    [Key]
    public int PKID { get; set; }

    public int FK_MobileQuackCat { get; set; }

    public string QuackSubCat { get; set; } = null!;
}
