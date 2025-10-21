using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblReg_MedicalEquipment
{
    [Key]
    public long Reg_MedicalEquipmentID { get; set; }

    [StringLength(150)]
    public string Reg_MedicalEquipmentDesc { get; set; } = null!;

    public int? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public int? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
