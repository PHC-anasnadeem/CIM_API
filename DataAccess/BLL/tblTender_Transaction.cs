using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTender_Transaction
{
    [Key]
    public int PKTender_rec_ID { get; set; }

    public int FKrec_ID { get; set; }

    [StringLength(250)]
    public string? Title { get; set; }

    public bool? isActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ClosingDate { get; set; }

    [StringLength(250)]
    public string? FileName { get; set; }

    public int? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public int? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? ClosingTime { get; set; }

    public bool isActive_Evaluation_Report { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Evaluation_Report_Inserted_Date { get; set; }

    [StringLength(250)]
    public string? Evaluation_Report_File_Name { get; set; }
}
