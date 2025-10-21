using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblStaffSummary")]
public partial class tblStaffSummary
{
    [Key]
    public long StaffSummary_recID { get; set; }

    public int? RegistrationID { get; set; }

    public int? Hcsp_recID { get; set; }

    public long? Position_Post { get; set; }

    public int? Sanctioned { get; set; }

    public int? Filled { get; set; }

    public int? Vacant { get; set; }

    public int? FullTime { get; set; }

    public int? OnCall { get; set; }

    public int? dataType { get; set; }

    public bool? isDeleted { get; set; }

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

    public int? PartTime { get; set; }
}
