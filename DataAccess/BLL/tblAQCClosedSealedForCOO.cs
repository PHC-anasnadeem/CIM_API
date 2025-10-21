using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCClosedSealedForCOO")]
public partial class tblAQCClosedSealedForCOO
{
    [StringLength(50)]
    [Unicode(false)]
    public string? name { get; set; }

    public int? Total { get; set; }

    [Key]
    public int ID { get; set; }
}
