using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblDistrict_Other
{
    [Key]
    public int District_Other_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string District_Name { get; set; } = null!;

    public int FkDistrict_Punjab_ID { get; set; }

    public bool Is_Active { get; set; }
}
