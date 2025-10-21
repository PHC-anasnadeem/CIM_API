using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint
{
    [Key]
    public int complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? subject { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintNature { get; set; }

    public int? hce_recID { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceName { get; set; }

    [StringLength(100)]
    public string? ComplaintStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintReportedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantTitle { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ComplainantName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainantAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantMohallah_UnionCouncil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantTehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantDistrict { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantCNICnumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantPTCL { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainantPatientRelationship { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AuthorizedComplainantName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AuthorizingPatientName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AuthorizationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientTitle { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PatientName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientDateofBirth { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientCNIC { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientSex { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PatientAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientMohallah_UnionCouncil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientDistrict { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientTehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientPTCL { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PatientProblemIdentificationDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_PTCL { get; set; }

    public string? ComplaintDetail { get; set; }

    [Unicode(false)]
    public string? ComplainantLoss { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? isComplaintmadetoHCE { get; set; }

    [Unicode(false)]
    public string? ComplaintmadetoHCE_staff { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintmadetoHCE_Date { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? ComplaintmadetoHCE_Outcome { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? isComplaintmadetoOther { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintmadetoOther_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintmadetoOther_Outcome { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintFileDate { get; set; }

    [Unicode(false)]
    public string? NatureofComplaint { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintScope { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantPostalCode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantFax { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainantEmail { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? PatientRelationshipDescription { get; set; }

    public bool? isPatientAlive { get; set; }

    public bool? isPatientDisabled { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? patientPostalCode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? patientFax { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? patientEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Fax { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Incharge { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_InchargeMobile { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_ComplaintPersonDetail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Request_to_Commission { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintStatus_Admin { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Docs_In_Pdf { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Age { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Mode_of_Entry { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Caseworker_Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Facility_Type { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Specialty { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Specialty_Other { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ComplaintFileDate_System { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintSource { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Category_PublicHCE { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Category_PublicHCE_Other { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst1_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider1_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation1_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst2_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider2_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation2_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst3_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider3_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation3_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst4_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider4_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation4_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst5_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider5_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation5_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst6_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider6_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation6_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst7_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider7_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation7_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst8_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider8_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation8_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst9_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider9_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation9_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintAgainst10_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ServiceProvider10_HCEDetails { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Designation10_HCEDetails { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlDate { get; set; }

    public int? hcsp_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicenseType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_District { get; set; }

    public bool? isAutopsy_PostMartemDone { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DataFixationComment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFixationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DataFixationBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Complaint_Current_Status_Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Complaint_Registered_Status_Date { get; set; }
}
