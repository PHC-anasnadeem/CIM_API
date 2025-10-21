using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_tblLicenseFee
{
    public int recID { get; set; }

    [StringLength(100)]
    public string? hceType { get; set; }

    [StringLength(100)]
    public string? hcesubType { get; set; }

    public double Reg_Fee { get; set; }

    public double PL_Fee { get; set; }

    public double RL_Fee { get; set; }

    public double RL_Renew_Fee { get; set; }

    public int? bedsStartLimit { get; set; }

    public int? bedsEndLimit { get; set; }

    public bool? isActive { get; set; }
}
