using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblQuackeryNature_Web_Transaction
{
    [Key]
    public int QuackeryImgTransID { get; set; }

    public int QuackeryImgID { get; set; }

    [StringLength(250)]
    public string? QuackeryNature_Name { get; set; }

    public string? QuackeryNature_Path { get; set; }

    [StringLength(250)]
    public string? PhcEnforcement_Name { get; set; }

    public string? PhcEnforcement_Path { get; set; }

    [StringLength(150)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
