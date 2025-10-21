using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblCallCategory")]
public partial class tblCallCategory
{
    public int recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? category { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? queryType { get; set; }

    public bool? isDeleted { get; set; }
}
