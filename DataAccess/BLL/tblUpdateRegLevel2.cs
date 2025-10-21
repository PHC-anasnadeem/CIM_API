using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblUpdateRegLevel2
{
    [Key]
    public int PKID { get; set; }

    public int FK_Level1ID { get; set; }

    [StringLength(50)]
    public string Description_Level2 { get; set; } = null!;
}
