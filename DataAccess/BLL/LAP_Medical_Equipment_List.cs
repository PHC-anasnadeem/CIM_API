using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Medical_Equipment_List
{
    [StringLength(150)]
    public string Reg_MedicalEquipmentDesc { get; set; } = null!;
}
