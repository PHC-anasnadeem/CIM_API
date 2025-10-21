using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblUpdateRegLevel1
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string Description_Level1 { get; set; } = null!;
}
