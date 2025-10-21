using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCEComplaint
{
    [Key]
    public int HCEcomplaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCHCEComplaintNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaintNature { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HCEcomplaintNature_Description { get; set; }

    public int? hce_recID { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceName { get; set; }

    [StringLength(100)]
    public string? ComplaintStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintReportedDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? HCEcomplaint_HCEName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? HCEcomplaint_Incharge { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HCEcomplaint_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaint_District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaint_Tehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaint_PostalCode { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaint_Mobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaint_PTCL { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaint_Fax { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HCEcomplaint_Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantTitle { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HCEComplainantAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantTehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantDistrict { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantCNICnumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantPTCL { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantPostalCode { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HCEComplainantEmail { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? HCEComplaintDetail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? HCEComplaint_ComplaintPersonDetail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? HCEComplaint_SuspectedPersonDetail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ProblemIdentificationDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Request_to_Commission { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? isComplaintmadetoOther { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintmadetoOther_Date { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ComplaintmadetoOther_Outcome { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? providedDocumnets { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintFileDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Scope { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Unicode(false)]
    public string? HCEComplaintLoss { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantDesignation { get; set; }

    [Unicode(false)]
    public string? NatureofComplaint { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? againstWhom { get; set; }

    [StringLength(250)]
    public string? ComplaintStatus_Admin { get; set; }

    [StringLength(250)]
    public string? Mode_of_Entry { get; set; }

    [StringLength(250)]
    public string? Caseworker_Name { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ComplaintFileDate_System { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintSource { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom_CNIC { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? againstWhom_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom_City { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom_Tehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom_District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom_Mobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom_PTCL { get; set; }

    public int? hcsp_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicenseType { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Facility_Type { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Complaint_Current_Status_Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Complaint_Registered_Status_Date { get; set; }
}
