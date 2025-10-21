using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBHUFacilityOutLook")]
public partial class tblBHUFacilityOutLook
{
    [Key]
    public long BHUFacilityOutLookID { get; set; }

    public string BHUFacilityOutLokkDesc { get; set; } = null!;
}
