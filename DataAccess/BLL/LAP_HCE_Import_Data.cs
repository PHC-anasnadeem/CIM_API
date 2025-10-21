using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_HCE_Import_Data
{
    public int Hcp_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RegularLicensedNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RL_Expiry_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Registration_Expire_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeRegistrationDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LicenseNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LicensedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? License_ExpiryDate { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string License_Type { get; set; } = null!;

    [StringLength(7)]
    [Unicode(false)]
    public string License_Status { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string Registeration_Status { get; set; } = null!;

    [StringLength(8)]
    [Unicode(false)]
    public string HCE_Status { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? HCE_Name { get; set; }

    public string? orgNameInUrdu { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? OLD_Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Establishment_Date { get; set; }

    public int? Beds { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Sector_Type { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Organization_Type { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HCE_Type { get; set; }

    [StringLength(150)]
    public string? Category_Type { get; set; }

    public int? Working_Days { get; set; }

    public int? Official_Timing { get; set; }

    public string? Address { get; set; }

    public string? AddressInUrdu { get; set; }

    public int? DivisionID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Division { get; set; }

    public int? District_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Tehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Town { get; set; }

    public int? City_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? City { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Fax_No { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Website { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Landline_No { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MobileNumber { get; set; }

    public int? isdeleted { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string InsertedBy { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PWS_ModifyBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? Comment_Register { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicenseType { get; set; }
}
