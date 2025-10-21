using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblStaffDetail_Transanction
{
    [Key]
    public long StaffDetailTrans_recID { get; set; }

    public int? RegistrationID { get; set; }

    public long? StaffDetail_recID { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Name { get; set; }

    public long? Designation_Position { get; set; }

    [StringLength(150)]
    public string? Qualification { get; set; }

    [StringLength(50)]
    public string? RegistrationNumber { get; set; }

    [StringLength(50)]
    public string? ContactNumber { get; set; }

    public bool? isDeleted { get; set; }

    public int? FullTime_OnCall { get; set; }

    public int? dataType { get; set; }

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

    [StringLength(50)]
    public string? WorkingTimeFrom { get; set; }

    [StringLength(50)]
    public string? WorkingTimeTo { get; set; }

    [StringLength(150)]
    public string? WeekDay { get; set; }
}
