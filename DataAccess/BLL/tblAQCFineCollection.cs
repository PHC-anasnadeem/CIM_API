using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCFineCollection")]
[Index("ChallanNo", Name = "IX_tblAQCFineCollection", IsUnique = true)]
public partial class tblAQCFineCollection
{
    [Key]
    public long AQCFineCollection_PKID { get; set; }

    [StringLength(50)]
    public string ChallanNo { get; set; } = null!;

    public string phcQuackSealNo_FK { get; set; } = null!;

    public double? FineCollectionAmount { get; set; }

    public double? DiscountAmount { get; set; }

    public int? DiscountFrom { get; set; }

    public int? isVerified { get; set; }

    public string? ERPInvoiceNo { get; set; }

    public int? PostedByFinance { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public string? DeSealedOrderNo { get; set; }

    public string? Comments { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FineCollectionDate { get; set; }

    public int? InstrumentType { get; set; }

    public string? InstrumentNumber { get; set; }

    public int? isSubmit { get; set; }
}
