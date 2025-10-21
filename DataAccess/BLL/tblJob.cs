using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblJob
{
    public int recID { get; set; }

    [StringLength(50)]
    public string? jobAX_recID { get; set; }

    [StringLength(150)]
    public string? positionTitle { get; set; }

    [StringLength(50)]
    public string? department { get; set; }

    public int? positions { get; set; }

    [StringLength(50)]
    public string? jobLevel { get; set; }

    [StringLength(150)]
    public string? JobType { get; set; }

    [StringLength(100)]
    public string? reportsTo { get; set; }

    [StringLength(100)]
    public string? directorate { get; set; }

    [StringLength(255)]
    public string? location { get; set; }

    public string? jobResponsibilities { get; set; }

    [StringLength(1000)]
    public string? qulification { get; set; }

    [StringLength(1000)]
    public string? experience { get; set; }

    public string? skills { get; set; }

    [StringLength(50)]
    public string? hiringManager { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? openDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? applicationDeadline { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? closeDate { get; set; }

    public bool? isActiveOnWeb { get; set; }

    [StringLength(250)]
    public string? JobAttachments { get; set; }

    [StringLength(50)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AXStatus { get; set; }

    public string? JobAd { get; set; }

    public string? HowtoApply { get; set; }

    public bool? isApplyOnline { get; set; }

    [StringLength(500)]
    public string? imgUrl { get; set; }

    public int? sequence_Order { get; set; }
}
