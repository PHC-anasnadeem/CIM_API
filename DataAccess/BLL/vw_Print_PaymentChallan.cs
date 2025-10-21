using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_Print_PaymentChallan
{
    public long Payment_DetailID { get; set; }

    public long? HCE_DetailID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ChallanNo { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Account_Code { get; set; } = null!;

    public int Collection_TypeID { get; set; }

    [Column(TypeName = "decimal(9, 2)")]
    public decimal? Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Due_Date { get; set; }

    public int? Instrument_TypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InstrumentNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NoticeNo { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? brief_desc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Trasactional_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? InsertedDate { get; set; }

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

    [StringLength(506)]
    public string? orgName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Collection_Title { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Instrument_Title { get; set; }

    public string? BankAccount { get; set; }

    [StringLength(50)]
    public string? BankName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dataType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgType { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PersonName { get; set; }

    public string? Address { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(150)]
    public string? ptclNumber { get; set; }

    [StringLength(150)]
    public string? MobileNumber { get; set; }

    public int? bedStrength { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationType { get; set; }

    public string? registrationNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType { get; set; }

    [StringLength(50)]
    public string ModuleName { get; set; } = null!;

    [StringLength(50)]
    public string ModuleValue { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string isPost { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string Status1 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Status { get; set; }

    [StringLength(50)]
    public string? FileNumber { get; set; }

    [Column(TypeName = "decimal(7, 0)")]
    public decimal? DiscountAmount { get; set; }

    public int? DiscountFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FineImposedDate { get; set; }

    [Column(TypeName = "decimal(7, 0)")]
    public decimal? FineDeposited { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DispatchDate { get; set; }
}
