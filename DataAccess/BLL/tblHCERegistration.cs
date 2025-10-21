using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHCERegistration")]
public partial class tblHCERegistration
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? registrationNumber { get; set; }

    public int? hce_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? hceID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? HCSPName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPDesignation { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? HCSPQualification { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPRegistrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSP_CNIC { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? HCSPMailingAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPTown { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPCity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPDistrict { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCSPMobile { get; set; }

    public int? hceLicenseID { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hcePreviousName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceBeginDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceLocation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceTown { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceCity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hcePhone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceEmail { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? hceType { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceOrganizationType { get; set; }

    public int? hceBedGrandTotal { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ApplicationType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ApplicationStatus { get; set; }

    public bool? Inspectorverified { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RegistrationAppSubmissionDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RegistrationApplicantSignature { get; set; }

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
    public string? hceIncorporationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOtherLicenseNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationApproveDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? registrationDocuments { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? hcePublicPrivate { get; set; }

    public int? Hcp_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationType { get; set; }

    public string? Comments { get; set; }

    public bool? isDistrictOther_Hce { get; set; }

    public bool? isDistrictOther_Hcsp { get; set; }

    public int? DivisionID_HCSP { get; set; }

    public int? DivisionID_HCE { get; set; }

    public int? FK_Public_Type_Facilitator { get; set; }

    [StringLength(150)]
    public string? Public_Type_Facilitator_Description { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? DataFixationComment { get; set; }

    public int? chairStrength { get; set; }

    [StringLength(500)]
    public string? hceOrganizationType_Old_Comment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEMobile { get; set; }

    public bool? isLicense_Fee_Submit { get; set; }
}
