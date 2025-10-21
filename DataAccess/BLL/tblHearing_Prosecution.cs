using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblHearing_Prosecution
{
    public int recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HearingID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HearingNumber { get; set; }

    public int? Complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HearingDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HearingTime { get; set; }

    [Unicode(false)]
    public string? PanelMembers { get; set; }

    [Unicode(false)]
    public string? PersonsSummoned { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees1_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees1_Designation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees2_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees2_Designation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees3_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees3_Designation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees4_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees4_Designation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees5_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? attendees5_Designation { get; set; }

    [Unicode(false)]
    public string? SpecialInvitees { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Complainant1_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Respondant1_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Complainant2_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Respondant2_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Complainant3_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Respondant3_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Complainant4_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Respondant4_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Complainant5_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Respondant5_Name { get; set; }

    [Unicode(false)]
    public string? examiniationOfParties { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? resultOfHearing { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? InvestigationOfficer { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InvestigationOfficerAuthorizationDt { get; set; }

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

    public int? isDelete { get; set; }

    public bool? HearingNotRequired { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson1 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig1 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson2 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig2 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson3 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig3 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson4 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig4 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson5 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig5 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson6 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig6 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson7 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig7 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson8 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig8 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson9 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig9 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedPerson10 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SummonedDesig10 { get; set; }

    public bool? AdjournedHearing { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AdjournedHearing_Date { get; set; }

    public bool? EvidenceRecorded { get; set; }

    public int? FK_HearingScheduler_ID { get; set; }
}
