using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblInspectionSurvayer
{
    [StringLength(255)]
    public string? Name { get; set; }

    [StringLength(255)]
    public string? Designation { get; set; }

    public double? Type { get; set; }

    [Key]
    public int ID { get; set; }
}
