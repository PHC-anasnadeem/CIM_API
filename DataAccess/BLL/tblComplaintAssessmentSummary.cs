using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblComplaintAssessmentSummary")]
public partial class tblComplaintAssessmentSummary
{
    public int recID { get; set; }

    public int Complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintReortedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintRiskRating { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? complaintAssignedTo { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? complaintSentBy { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? complainantName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complainantMobile { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? complainantAddress { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? respondentName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? respondentRegNo { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? respondentAddress { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? patientName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? patientMoblie { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? patientAddress { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? personsAccused { get; set; }

    [Unicode(false)]
    public string? complaintDescription { get; set; }

    [Unicode(false)]
    public string? issuesToBeInvestigated { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? OrganizationInvolved { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? investigationDeadline { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? responseDeadline { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? medicalRecord_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LegalRecord_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientFile_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Affidavits_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AuthorityLetter_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CNICcopy_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AcknowledgementToComplainant_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? infoToRespondent_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? WrittenStatement_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DocumentReview_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConvernedPartyMeeting1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConvernedPartyMeeting1_date { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ConvernedPartyMeeting1_Venue { get; set; }

    [Unicode(false)]
    public string? ConvernedPartyMeeting1_Attendees { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConvernedPartyMeeting2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ConvernedPartyMeeting2_date { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ConvernedPartyMeeting2_Venue { get; set; }

    [Unicode(false)]
    public string? ConvernedPartyMeeting2_Attendees { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ActionPlan1 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Person1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date1 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ActionPlan2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Person2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ActionPlan3 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Person3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date3 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ActionPlan4 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Person4 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date4 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ActionPlan5 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Person5 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date5 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TelephoneConversation_Date { get; set; }

    [Unicode(false)]
    public string? TelephoneConversation_InText { get; set; }

    [Unicode(false)]
    public string? InvestigationSummary { get; set; }

    [Unicode(false)]
    public string? HearingSummary { get; set; }

    [Unicode(false)]
    public string? DecisionsSummary { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? InvestigationOfficer { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InvestigationOfficerAuthorizationDt { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ADComplaints { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ADComplaintsAuthorizationDt { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DirectorComplaints { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DirectorComplaintsAuthorizationDt { get; set; }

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
}
