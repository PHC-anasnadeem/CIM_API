using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHSPForReport")]
public partial class tblHSPForReport
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    public string Descriptions { get; set; } = null!;
}
