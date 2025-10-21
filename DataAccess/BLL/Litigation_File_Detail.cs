using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class Litigation_File_Detail
{
    [Key]
    public int Litigation_File_ID { get; set; }

    public int? Litigation_Section_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? File_Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? File_Path { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Category { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Title { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Description { get; set; }

    public int? Case_Litigation_ID { get; set; }
}
