using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblStatusOfComplianceForReport")]
public partial class tblStatusOfComplianceForReport
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    public string StatusOfCompliance { get; set; } = null!;
}
