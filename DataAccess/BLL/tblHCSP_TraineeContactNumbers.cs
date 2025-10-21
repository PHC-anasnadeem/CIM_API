using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblHCSP_TraineeContactNumbers
{
    [StringLength(50)]
    [Unicode(false)]
    public string? PhcRegistrationNumber { get; set; }

    public string ContactNumbers { get; set; } = null!;
}
