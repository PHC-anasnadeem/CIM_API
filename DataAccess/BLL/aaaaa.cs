using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("aaaaa")]
public partial class aaaaa
{
    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? License_Number { get; set; }

    public bool? License_Issue_Status { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? License_Issue_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? License_Expiry_Date { get; set; }

    public bool? is_License_Latter_Sent { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string License_Type { get; set; } = null!;

    public int? License_Type_ID { get; set; }

    [StringLength(4000)]
    public string? Reason { get; set; }
}
