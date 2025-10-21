using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblLitigation_Counsel_Detail_Transaction
{
    [Key]
    public int Counsel_Detail_Trans_ID { get; set; }

    public int FK_Counsel_Detail_ID { get; set; }

    public int Fk_Case_Litigation_ID { get; set; }

    public int Fk_Counsel_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Assignment_From_Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Assignment_To_Date { get; set; }

    [StringLength(50)]
    public string? PO_Number { get; set; }

    public double? Professional_Fee { get; set; }

    public double? Expense { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }
}
