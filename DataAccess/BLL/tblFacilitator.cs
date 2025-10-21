using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblFacilitator")]
public partial class tblFacilitator
{
    [Key]
    public int PKFacilitatorID { get; set; }

    [StringLength(50)]
    public string FacilitatorName { get; set; } = null!;

    public int? TrainingTypeID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Designation { get; set; }

    public int? isDelete { get; set; }
}
