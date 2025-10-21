using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblReg_MedicalStaff
{
    [Key]
    public long Reg_MedicalStaffID { get; set; }

    [StringLength(250)]
    public string? Reg_MedicalStaffDesc { get; set; }

    public int? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public int? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
