using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblTehsil")]
public partial class tblTehsil
{
    [Key]
    public long TehsilID { get; set; }

    [StringLength(50)]
    public string TehsilDesc { get; set; } = null!;

    public long DistrictID { get; set; }
}
