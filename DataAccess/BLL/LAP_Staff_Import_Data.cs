using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Staff_Import_Data
{
    public long StaffDetail_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Name { get; set; }

    public int? RegistrationID { get; set; }

    [StringLength(250)]
    public string? reg_medicalstaffdesc { get; set; }

    [StringLength(150)]
    public string? Qualification { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string? Employee_Type { get; set; }

    [StringLength(50)]
    public string? RegistrationNumber { get; set; }

    [StringLength(50)]
    public string? ContactNumber { get; set; }

    public int FullTime_OnCall { get; set; }

    public int? dataType { get; set; }

    public bool isDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }
}
