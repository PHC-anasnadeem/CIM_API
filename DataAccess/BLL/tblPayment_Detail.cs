using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Index("ChallanNo", Name = "IX_tblPayment_Detail", IsUnique = true)]
public partial class tblPayment_Detail
{
    [Key]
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

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public int? DepartmentID { get; set; }

    public int? SrNo { get; set; }

    public int? BankID { get; set; }

    public bool? isPost { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Status { get; set; }

    public bool? isERPintegrated { get; set; }

    [StringLength(150)]
    public string? invoiceNum { get; set; }

    [StringLength(50)]
    public string? invoiceStatus { get; set; }

    [StringLength(50)]
    public string? FileNumber { get; set; }

    [Column(TypeName = "decimal(7, 0)")]
    public decimal? DiscountAmount { get; set; }

    public int? DiscountFrom { get; set; }

    public bool? isDuplicate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FineImposedDate { get; set; }

    [Column(TypeName = "decimal(7, 0)")]
    public decimal? FineDeposited { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DispatchDate { get; set; }

    [ForeignKey("Collection_TypeID")]
    [InverseProperty("tblPayment_Detail")]
    public virtual tblCollection_Type Collection_Type { get; set; } = null!;

    [ForeignKey("Instrument_TypeID")]
    [InverseProperty("tblPayment_Detail")]
    public virtual tblInstrument_Type? Instrument_Type { get; set; }
}
