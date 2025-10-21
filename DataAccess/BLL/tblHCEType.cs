using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHCEType")]
public partial class tblHCEType
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    public string TypeName { get; set; } = null!;
}
