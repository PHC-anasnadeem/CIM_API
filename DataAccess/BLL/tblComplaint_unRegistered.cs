using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblComplaint_unRegistered
{
    public int recID { get; set; }

    public int? unRegistered_Complaints { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }
}
