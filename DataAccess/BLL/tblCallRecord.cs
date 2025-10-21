using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblCallRecord")]
public partial class tblCallRecord
{
    public int recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? call_regID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? callCategory { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? queryType { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? callerName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? callerDesignation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CallerCNIC { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? callerMobile { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? callerEmail { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? HCEname { get; set; }

    public int? bedStrength { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? callerDistrict { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? question { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? agentName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? queryStatus { get; set; }

    public int? callCount { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? otherCategory { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? otherQuery { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caller_CLInumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caller_RecDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caller_RecTime { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? caller_Location { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caller_DisposedTime { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caller_DisposedDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackAddress { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackStreet { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackMohalla { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackCity { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackDistrict { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? otherDistrict_Quack { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackClinic { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? quackMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? quackLandLine { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? quackFeatures { get; set; }
}
