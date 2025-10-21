using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblExpertPool")]
public partial class tblExpertPool
{
    [Key]
    public int iExpertID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vTitle { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? vExpertName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? vQualification { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? vExpereince { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vJobStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vPTCLNO { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vMobNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vEmail { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vLocation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vAvailFrom1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vAvailTo1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vAvailFrom2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vAvailTo2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vAvailFrom3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vAvailTo3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vOrganization { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vAggrementType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? vIsTrained { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vTrainingName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dTrainingDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vDesignation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vSurveyConducted { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vEditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dEditedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? vInsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dInsertedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Module { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? vSpeciality { get; set; }
}
