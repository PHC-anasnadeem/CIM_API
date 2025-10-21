using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblDistrict_Punjab
{
    [StringLength(255)]
    public string? District { get; set; }

    [StringLength(50)]
    public string? GeoDistribution { get; set; }

    [Key]
    public int ID { get; set; }

    public int? DivisionID { get; set; }
}
