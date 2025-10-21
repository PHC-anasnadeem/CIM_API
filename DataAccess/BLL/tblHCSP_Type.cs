using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCSP_Type
{
    [Key]
    public long HCSP_TypeID { get; set; }

    public string HCSP_TypeDesc { get; set; } = null!;

    [StringLength(50)]
    public string? HCSP_TypeValue { get; set; }
}
