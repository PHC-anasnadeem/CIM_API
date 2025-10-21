using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblPublic_Type_Facilitator
{
    [Key]
    public int PK_Public_Type_Facilitator { get; set; }

    [StringLength(50)]
    public string Sector_Type { get; set; } = null!;

    [StringLength(50)]
    public string? Dept_OtherType { get; set; }

    [StringLength(150)]
    public string? Description { get; set; }

    public bool? isDeleted { get; set; }
}
