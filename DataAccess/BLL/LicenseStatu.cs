using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class LicenseStatu
{
    [Key]
    public long LicenseStatusID { get; set; }

    public string LicenseStatusDesc { get; set; } = null!;

    public string LicenseStatusValue { get; set; } = null!;
}
