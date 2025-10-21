using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetPHC_CensusCombineData
{
    public int? Hcp_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dataType { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? orgName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgClass { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PersonName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Province { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ptclNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MobileNumber { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? personalEmail { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? orgEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgWebsite { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? orgServices { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Qualification { get; set; }

    public int? bedStrength { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationNumber { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Issue_RenewDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpiryDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicenseNumber { get; set; }

    public int? hce_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicense_Issue_RenewDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicense_ExpiryDate { get; set; }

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
    public string? phcRegistrationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcProvisionalLicensedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegularLicensedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegularLicensedNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? unionCouncil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? City { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Tehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? regAppNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PLAppNo { get; set; }

    [Unicode(false)]
    public string? Comment { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? submittedDocs { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? missingDocs { get; set; }

    public bool? isAllDocs_Completed { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? status_Admin { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? status_Label { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Comment_Register { get; set; }

    public bool? isFileScrutinize { get; set; }

    public bool? isRegCertIssued { get; set; }

    [StringLength(100)]
    public string? regCertNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? regCertIssueDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? noRegCertReason { get; set; }

    public bool? isRegCertLetterSent { get; set; }

    public bool? isPLFeeReceived { get; set; }

    [StringLength(50)]
    public string? plFeeChequeNo { get; set; }

    public double? plFeeChequeAmount { get; set; }

    public bool? isPLCertIssued { get; set; }

    [StringLength(100)]
    public string? plCertNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? plCertIssueDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? noPLCertIssueReason { get; set; }

    public bool? isPLCertLetterSent { get; set; }

    public bool? isHCETraining { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceTrainingDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceTrainnee_Designation { get; set; }

    public bool? isPreeAssessment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? preeAssessmentDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? preeAssessmentTeamLead { get; set; }

    public bool? isRegularAssessment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? regularAssessmentDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? regularAssessmentTeamLead { get; set; }

    public bool? isRLFeeReceived { get; set; }

    [StringLength(50)]
    public string? rlFeeChequeNo { get; set; }

    public double? rlFeeChequeAmount { get; set; }

    public bool? isRLCertIssued { get; set; }

    public bool? isERPintegrated { get; set; }

    [StringLength(100)]
    public string? rlCertNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? rlCertIssueDate { get; set; }

    public bool? isRenewalFeeReceived { get; set; }

    [StringLength(50)]
    public string? renewalFeeChequeNo { get; set; }

    public double? renewalFeeChequeAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CNIC_Number { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcDeRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcDeRegistrationDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? orgName_Old { get; set; }

    public bool? isFromComplaint { get; set; }

    public bool? isDistrictOther { get; set; }

    public int? PreAssessmentScore { get; set; }

    public bool? isPreAssessmentQualified { get; set; }

    public int? cabinetNumber { get; set; }

    public int? shelfNumber { get; set; }

    public bool? isFromQuackRegister { get; set; }

    public bool? isFromQuackSealedRegister { get; set; }

    public bool? isFieldWorker { get; set; }

    public int? FK_FieldWorkerID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FormReceivedDate_FieldWorker { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Professional_RegExpirayDate { get; set; }

    public int? DivisionID { get; set; }

    public int? SubmitFrom { get; set; }

    public int? uu_db_id { get; set; }

    public int flag { get; set; }

    public double? lat { get; set; }

    public double? lng { get; set; }

    public int id { get; set; }

    [StringLength(255)]
    public string? hce_name { get; set; }

    [StringLength(1000)]
    public string? postal_address { get; set; }

    [StringLength(15)]
    public string? hcsp_cnic { get; set; }

    [StringLength(20)]
    public string? hcsp_phone { get; set; }

    public int? final_id { get; set; }

    [StringLength(50)]
    public string? CensusDistrict { get; set; }

    [StringLength(255)]
    public string? hcsp_name { get; set; }

    [StringLength(50)]
    public string? reg_number { get; set; }
}
