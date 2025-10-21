using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblphcRegNumNotDeleted")]
public partial class tblphcRegNumNotDeleted
{
    [StringLength(50)]
    public string? phcRegNumNotDeleted { get; set; }
}
