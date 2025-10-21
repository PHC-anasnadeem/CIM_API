using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_ConvictionType
{
    [Key]
    public int ConvictionTypeID { get; set; }

    [StringLength(50)]
    public string ConvictionTypeDesc { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int isDeleted { get; set; }
}
