using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCDecision")]
public partial class tblBOCDecision
{
    [Key]
    public int BOCDecisionID { get; set; }

    public int Complaint_ID { get; set; }

    public int HCSP_RecID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime BOCMeetingDate { get; set; }

    public string BOCDecision { get; set; } = null!;

    public int NoofQuacks { get; set; }

    public int NoofDoc { get; set; }

    public int NoofDocCumOwner { get; set; }

    public int NoofNurses { get; set; }

    public int NoofLHVs { get; set; }

    public int NoofHomepaths { get; set; }

    public bool? Litigation { get; set; }

    [StringLength(50)]
    public string? LitigationCourt { get; set; }

    public bool? LitigationConcluded { get; set; }

    public string? LitigationConcludedDesc { get; set; }

    public long InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public long? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    public bool? CasePresentedToBOC { get; set; }

    public int? LitigationDistrictID { get; set; }

    public int? LitigationCouncilorID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LitigationNextHearingDate { get; set; }

    [StringLength(100)]
    public string? ComplaintNo { get; set; }

    public bool? CaseChallenged_inCourt { get; set; }

    [ForeignKey("LitigationCouncilorID")]
    [InverseProperty("tblBOCDecisions")]
    public virtual tblBOCCouncilor? LitigationCouncilor { get; set; }

    [InverseProperty("BOCDecision")]
    public virtual ICollection<tblBOCDecisionCommunicated> tblBOCDecisionCommunicateds { get; set; } = new List<tblBOCDecisionCommunicated>();

    [InverseProperty("BOCDecision")]
    public virtual ICollection<tblBOCDecisionFinalAction> tblBOCDecisionFinalActions { get; set; } = new List<tblBOCDecisionFinalAction>();

    [InverseProperty("BOCDecision")]
    public virtual ICollection<tblBOCDecisionReminder> tblBOCDecisionReminders { get; set; } = new List<tblBOCDecisionReminder>();
}
