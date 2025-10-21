using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_Print_PaymentChallan_Licensing
{
    public int Payment_DetailID { get; set; }

    public int HCE_DetailID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChallanNo { get; set; }

    public int? Account_Code { get; set; }

    public int? Collection_TypeID { get; set; }

    public double? Amount { get; set; }

    public int? Due_Date { get; set; }

    public int? Instrument_TypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? instrumentDate { get; set; }

    [StringLength(100)]
    public string? InstrumentNo { get; set; }

    public int? NoticeNo { get; set; }

    public int? brief_desc { get; set; }

    public int? Trasactional_Date { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public int? DepartmentID { get; set; }

    public int? SrNo { get; set; }

    public int? BankID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcRegistrationNumber { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? orgName { get; set; }

    public int? Collection_Title { get; set; }

    [StringLength(100)]
    public string? Instrument_Title { get; set; }

    public int? BankAccount { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? bankName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dataType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PersonName { get; set; }

    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ptclNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MobileNumber { get; set; }

    public int? bedStrength { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationType { get; set; }

    public string? registrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType { get; set; }

    public int? ModuleName { get; set; }

    public int? ModuleValue { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string isPost { get; set; } = null!;

    [StringLength(50)]
    public string? Status { get; set; }
}
