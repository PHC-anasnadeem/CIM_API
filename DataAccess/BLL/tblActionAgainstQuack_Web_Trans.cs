using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblActionAgainstQuack_Web_Trans
{
    [Key]
    public int ActionAgainstQuackID_Trans { get; set; }

    public int? ActionAgainstQuackID { get; set; }

    public int? ImageSequence { get; set; }

    [StringLength(250)]
    public string? ImageName { get; set; }

    public string? ImagePath { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
