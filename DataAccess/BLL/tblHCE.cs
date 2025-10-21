using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHCE")]
public partial class tblHCE
{
    [Key]
    public int hce_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceID { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? hceContactPersonName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceContactPersonDesignation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceContactPersonPhone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceContactPersonMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceContactPersonFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceContactPersonEmail { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? hceType { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceOrganizationType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceIncorporationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOtherLicenseNumber { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? externalValidationEgency { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? externalValidationAward { get; set; }

    [Unicode(false)]
    public string? hceServices { get; set; }

    public int? hceBedMaleTotal { get; set; }

    public int? hceBedFemaleTotal { get; set; }

    public int? hceBedGrandTotal { get; set; }

    public int? bedMale_Medical { get; set; }

    public int? bedFemale_Medical { get; set; }

    public int? bedMale_Surgical { get; set; }

    public int? bedFemale_Surgical { get; set; }

    public int? bedMale_IntensiveCare { get; set; }

    public int? bedFemale_IntensiveCare { get; set; }

    public int? bedMale_Neonatal { get; set; }

    public int? bedFemale_Neonatal { get; set; }

    public int? bedMale_Emergency { get; set; }

    public int? bedFemale_Emergency { get; set; }

    public int? bedMale_Opt { get; set; }

    public int? bedFemale_Opt { get; set; }

    public int? hceBedCapacity_recID { get; set; }

    public int? hceOffsiteLocation_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteHceType1 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? offsiteHceName1 { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? offsiteAddress1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offisiteCity1 { get; set; }

    public int? offsiteBedCapacity1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteTelephone1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteFax1 { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? offsiteServices1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteHceType2 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? offsiteHceName2 { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? offsiteAddress2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offisiteCity2 { get; set; }

    public int? offsiteBedCapacity2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteTelephone2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteFax2 { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? offsiteServices2 { get; set; }

    public int? hcePartTimeStaff { get; set; }

    public int? hceFullTimeStaff { get; set; }

    public int? hceTotalStaff { get; set; }

    public int? hceStaff_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceAvailableBuildingPlan { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceIsRemodlingIn5yr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceFloors { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceAreaSqFt { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParkingSqFt { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceGenerator { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceChiller { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceBiomedicalEquipment { get; set; }

    public int? hceManagement_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerTitle { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceOwnerAddress { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceOwnerMailingAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerTown { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerCity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPerson { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonTitle { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonHold { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hcePreviousOwnerName1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hcePreviousOwnerName2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hcePreviousOwnerName3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceIsOwnedbyAnotherOrg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompBusiness { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompOwnershipType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompCity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompContactPerson { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParentCompContactPersonMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ProvisionalLicensingApplicant { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ProvisionalLicensingApplicantSignature { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ProvisionalLicensingAppSubmissionDate { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? ApplicationStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ApplicationType { get; set; }

    public int? isDeleted { get; set; }

    public int? bedMale_Other { get; set; }

    public int? bedFemale_Other { get; set; }

    public bool? Inspectorverified { get; set; }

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

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonDesignation { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    public int? bedUnisex_Medical { get; set; }

    public int? bedUnisex_Surgical { get; set; }

    public int? bedUnisex_IntensiveCare { get; set; }

    public int? bedUnisex_Neonatal { get; set; }

    public int? bedUnisex_Emergency { get; set; }

    public int? bedUnisex_Opt { get; set; }

    public int? bedUnisex_Other { get; set; }

    public int? hceBedUnisexTotal { get; set; }

    public double? LicenseFee { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Hce_Category { get; set; }

    public bool? is_Integrated { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? hceType_Pvt { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hcePublicPrivate { get; set; }

    public bool? isDistrictOther_Hce { get; set; }

    public bool? isDistrictOther_Hcsp { get; set; }

    public int? DivisionID_HCSP { get; set; }

    public int? DivisionID_HCE { get; set; }

    public int? FK_Public_Type_Facilitator { get; set; }

    [StringLength(150)]
    public string? Public_Type_Facilitator_Description { get; set; }

    public int? chairStrength { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Fixation_Comment { get; set; }

    [StringLength(500)]
    public string? hceOrganizationType_Old_Comment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCEMobile { get; set; }
}
