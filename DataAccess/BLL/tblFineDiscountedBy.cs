using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblFineDiscountedBy")]
public partial class tblFineDiscountedBy
{
    [Key]
    public int PKFineDiscountedByID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? discountedBy { get; set; }

    public bool? isDeleted { get; set; }
}
