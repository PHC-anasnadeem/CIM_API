using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("LIST1Load$")]
public partial class LIST1Load_
{
    [Column("File No#")]
    public double? File_No_ { get; set; }

    [Column("Court Name")]
    [StringLength(255)]
    public string? Court_Name { get; set; }

    [Column("Disposal Nature")]
    [StringLength(255)]
    public string? Disposal_Nature { get; set; }
}
