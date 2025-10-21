using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Machinery_Import_Data
{
    [StringLength(150)]
    [Unicode(false)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(150)]
    public string MachineryDesc { get; set; } = null!;

    public long MachineryID { get; set; }

    public int RegistrationID { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    public long? Reg_MachineryID { get; set; }

    public int? Number { get; set; }

    public int? Functional { get; set; }

    public int? NonFunctional { get; set; }

    [StringLength(500)]
    public string? MakeModel { get; set; }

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
}
