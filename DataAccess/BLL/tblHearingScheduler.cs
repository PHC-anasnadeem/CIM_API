using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblHearingScheduler")]
public partial class tblHearingScheduler
{
    public int recID { get; set; }

    public int? complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? hearingDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hearingTime { get; set; }

    [StringLength(150)]
    public string? caseworkerName { get; set; }

    [StringLength(50)]
    public string? hearingRoom { get; set; }

    [StringLength(150)]
    public string? hearingStatus { get; set; }

    public bool? isDone { get; set; }

    [StringLength(500)]
    public string? cancellationReason { get; set; }

    [StringLength(150)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(250)]
    public string? DataFixationComment { get; set; }

    public int? Fk_Prosecution_ID { get; set; }

    public bool? is_From_HCE { get; set; }
}
