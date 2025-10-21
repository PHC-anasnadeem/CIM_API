using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_HCE_Complaint
{
    public int HCEcomplaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEcomplaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCHCEComplaintNo { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? ProblemIdentificationDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Request_to_Commission { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ComplaintmadetoOther_Outcome { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintFileDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Scope { get; set; }

    [Unicode(false)]
    public string? NatureofComplaint { get; set; }

    [StringLength(250)]
    public string? ComplaintStatus_Admin { get; set; }

    [StringLength(250)]
    public string? Mode_of_Entry { get; set; }

    public int? hcsp_recID { get; set; }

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

    [StringLength(250)]
    [Unicode(false)]
    public string? Facility_Type { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? HCEComplaint_ComplaintPersonDetail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? HCEComplaint_SuspectedPersonDetail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEComplainantDesignation { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? againstWhom { get; set; }

    [Unicode(false)]
    public string? HCEComplaintLoss { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintSource { get; set; }

    [StringLength(250)]
    public string? Caseworker_Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    public int is_active { get; set; }

    public int ComplaintStatus_ID { get; set; }

    public int PatientTitle_ID { get; set; }

    public int FK_CMPT_Web_Status_ID { get; set; }

    public int Complaint_Scope_ID { get; set; }

    public int Mode_Of_Entry_ID { get; set; }

    public int ComplainantTitle_ID { get; set; }

    public int ComplainantTehsil_ID { get; set; }

    public int ComplainantDistrict_ID { get; set; }

    public int Caseworker_Name_ID { get; set; }

    public int patientTehsil_ID { get; set; }

    public int patientDistrict_ID { get; set; }

    public int fk_complaint_seq { get; set; }

    public int fk_district_hce_ID { get; set; }

    public int fk_Tehsil_hce_ID { get; set; }

    public int fk_hce_level_1_service_seq { get; set; }

    public int fk_phc_lic_type_seq { get; set; }

    public int specialty_seq_id { get; set; }

    public int facility_seq_id { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string FK_Licensing_Master_OID { get; set; } = null!;
}
