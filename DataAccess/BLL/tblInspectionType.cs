using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblInspectionType")]
public partial class tblInspectionType
{
    [Key]
    public long InspectionTypeID { get; set; }

    [StringLength(50)]
    public string InspectionTypeDesc { get; set; } = null!;
}
