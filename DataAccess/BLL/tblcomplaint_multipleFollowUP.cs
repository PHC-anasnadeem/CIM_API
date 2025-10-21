using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblcomplaint_multipleFollowUP
{
    public int recID { get; set; }

    public int? complaint_ID { get; set; }

    public int? multipleHCE_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? intimationType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? intimationDate { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? comments { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }
}
