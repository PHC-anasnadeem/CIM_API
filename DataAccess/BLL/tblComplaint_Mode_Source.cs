using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_Mode_Source
{
    [Key]
    public int PKModSourceID { get; set; }

    [StringLength(50)]
    public string? Original { get; set; }

    [StringLength(50)]
    public string? Transformed_Ver { get; set; }
}
