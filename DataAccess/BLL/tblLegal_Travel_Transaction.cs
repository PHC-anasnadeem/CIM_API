using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblLegal_Travel_Transaction
{
    [Key]
    public int Legal_Travel_Trans_ID { get; set; }

    public int? FK_Legal_Travel_ID { get; set; }

    public int? FK_Case_Litigation_ID { get; set; }

    public int? FK_Counsel_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? From_Date { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? To_Date { get; set; }

    [StringLength(1000)]
    public string? Travel_Purpose { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? IsDeleted { get; set; }
}
