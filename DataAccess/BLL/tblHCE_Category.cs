using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCE_Category
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    public string? category { get; set; }

    public int? bedsStartLimit { get; set; }

    public int? bedsEndLimit { get; set; }

    public string? comments { get; set; }

    [StringLength(150)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
