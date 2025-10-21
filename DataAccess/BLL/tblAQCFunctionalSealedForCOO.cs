using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCFunctionalSealedForCOO")]
public partial class tblAQCFunctionalSealedForCOO
{
    [StringLength(50)]
    [Unicode(false)]
    public string? name { get; set; }

    public int? Total { get; set; }

    [Key]
    public int ID { get; set; }
}
