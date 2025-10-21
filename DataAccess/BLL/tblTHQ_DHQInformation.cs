using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQInformation
{
    [Key]
    public long THQ_DHQInfoID { get; set; }

    [StringLength(50)]
    public string THQ_DHQFacilityCode { get; set; } = null!;

    public string THQ_DHQName { get; set; } = null!;

    public int NoOfBeds { get; set; }

    public long DistrictID { get; set; }

    public long TehsilID { get; set; }

    public string THQ_DHQMSName { get; set; } = null!;

    public int BasicPayScale { get; set; }

    [StringLength(50)]
    public string Qualification { get; set; } = null!;

    [StringLength(50)]
    public string? MobileNo { get; set; }

    [StringLength(50)]
    public string? PhoneNo { get; set; }

    public string? EmailAddress { get; set; }

    [StringLength(50)]
    public string? FilledByName { get; set; }

    [StringLength(50)]
    public string? FilledByDesignation { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FilledDate { get; set; }

    public int? Hcp_RecID { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    public DateOnly? EditedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SurveyDate { get; set; }

    public string? Comments { get; set; }

    public bool? DistrictSupportManagerPosted { get; set; }

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tbTHQ_DHQInfo_MedicalEquipment> tbTHQ_DHQInfo_MedicalEquipment { get; set; } = new List<tbTHQ_DHQInfo_MedicalEquipment>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tbTHQ_DHQInfo_NonMedicalEquipment> tbTHQ_DHQInfo_NonMedicalEquipment { get; set; } = new List<tbTHQ_DHQInfo_NonMedicalEquipment>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tbTHQ_DHQInfo_StaffResidence> tbTHQ_DHQInfo_StaffResidence { get; set; } = new List<tbTHQ_DHQInfo_StaffResidence>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tblTHQ_DHQInfo_AlliedInstitute> tblTHQ_DHQInfo_AlliedInstitute { get; set; } = new List<tblTHQ_DHQInfo_AlliedInstitute>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tblTHQ_DHQInfo_DisposalWasteMode> tblTHQ_DHQInfo_DisposalWasteMode { get; set; } = new List<tblTHQ_DHQInfo_DisposalWasteMode>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tblTHQ_DHQInfo_FacilityOutLook> tblTHQ_DHQInfo_FacilityOutLook { get; set; } = new List<tblTHQ_DHQInfo_FacilityOutLook>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tblTHQ_DHQInfo_HumanResource> tblTHQ_DHQInfo_HumanResource { get; set; } = new List<tblTHQ_DHQInfo_HumanResource>();

    [InverseProperty("THQ_DHQInfo")]
    public virtual ICollection<tblTHQ_DHQInfo_Utility> tblTHQ_DHQInfo_Utility { get; set; } = new List<tblTHQ_DHQInfo_Utility>();
}
