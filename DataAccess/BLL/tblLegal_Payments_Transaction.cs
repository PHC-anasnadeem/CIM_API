using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblLegal_Payments_Transaction
{
    [Key]
    public int Legal_Payment_Trans_ID { get; set; }

    public int FK_Legal_Payment_ID { get; set; }

    public int FK_Case_Litigation_ID { get; set; }

    public int FK_Counsel_ID { get; set; }

    [StringLength(50)]
    public string? PO_Number { get; set; }

    public int FK_Payment_Type_ID { get; set; }

    [StringLength(50)]
    public string? Invoice_Number { get; set; }

    public double Invoice_Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Invoice_Date { get; set; }

    public double? Instrument_Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Instrument_Date { get; set; }

    [StringLength(50)]
    public string? Instrument_Number { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? IsDeleted { get; set; }

    public double? exceed_shortageAmount { get; set; }

    [StringLength(150)]
    public string? Comment_Detail { get; set; }

    public int? FK_Counsel_Detail_ID { get; set; }
}
