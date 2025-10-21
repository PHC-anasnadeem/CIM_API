using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class Public_Private
{
    [Key]
    public long Public_PrivateID { get; set; }

    [Column("Public_Private")]
    [StringLength(50)]
    public string Public_Private1 { get; set; } = null!;
}
