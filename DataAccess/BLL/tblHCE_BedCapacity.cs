using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCE_BedCapacity
{
    [Key]
    public int hceBedCapacity_recID { get; set; }

    public int? hec_recID { get; set; }

    public int? hecID { get; set; }

    public int? bedMale_Medical { get; set; }

    public int? bedFemale_Medical { get; set; }

    public int? bedMale_Surgical { get; set; }

    public int? bedFemale_Surgical { get; set; }

    public int? bedMale_IntensiveCare { get; set; }

    public int? bedFemale_IntensiveCare { get; set; }

    public int? bedMale_Neonatal { get; set; }

    public int? bedFemale_Neonatal { get; set; }

    public int? bedMale_Emergency { get; set; }

    public int? bedFemale_Emergency { get; set; }

    public int? bedMale_Opt { get; set; }

    public int? bedFemale_Opt { get; set; }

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
