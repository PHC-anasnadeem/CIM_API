using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("regnofromjavedsb")]
public partial class regnofromjavedsb
{
    [Column("Sr# No# ")]
    public double? Sr__No__ { get; set; }

    [Column("Reg# No#")]
    public double? Reg__No_ { get; set; }
}
