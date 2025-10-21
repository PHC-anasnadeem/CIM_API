using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblLicensePyament_RegNum
{
    public int? hcpID { get; set; }

    [StringLength(50)]
    public string? phcRegNum { get; set; }

    [StringLength(100)]
    public string? instNum { get; set; }
}
