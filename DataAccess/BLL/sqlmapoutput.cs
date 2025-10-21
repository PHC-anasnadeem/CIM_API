using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("sqlmapoutput")]
public partial class sqlmapoutput
{
    [Key]
    public int id { get; set; }

    [StringLength(4000)]
    public string? data { get; set; }
}
