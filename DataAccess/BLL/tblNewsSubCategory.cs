using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblNewsSubCategory")]
public partial class tblNewsSubCategory
{
    [Key]
    public int NewsSubCatID { get; set; }

    public int NewsCatID { get; set; }

    [StringLength(150)]
    public string NewsSubCatDesc { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }
}
