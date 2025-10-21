using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class Complaint_Update_8FEB2021
{
    [StringLength(8)]
    [Unicode(false)]
    public string complaintNum { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Reg_date { get; set; }
}
