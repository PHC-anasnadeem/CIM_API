using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class HCEStatu
{
    [Key]
    public long ID { get; set; }

    [StringLength(50)]
    public string StatusDesc { get; set; } = null!;
}
