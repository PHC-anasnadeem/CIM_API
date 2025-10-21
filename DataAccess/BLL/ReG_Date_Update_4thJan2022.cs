using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class ReG_Date_Update_4thJan2022
{
    [StringLength(10)]
    [Unicode(false)]
    public string phcRegistrationDate { get; set; } = null!;

    public int isdeleted { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string phcregistrationnumber { get; set; } = null!;
}
