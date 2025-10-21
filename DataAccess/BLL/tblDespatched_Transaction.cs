using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblDespatched_Transaction
{
    public int recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? despatched_Status { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Transaction_By { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Transaction_Date { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Comments { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? despatched_recID { get; set; }
}
