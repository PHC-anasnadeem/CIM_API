using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("HCEFileReceivedCount")]
public partial class HCEFileReceivedCount
{
    [Key]
    public int HCEFileRecivedID { get; set; }

    public int? NewSoft { get; set; }

    public int? NewHard { get; set; }

    public int? UpdateSoft { get; set; }

    public int? UpdateHard { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? InsertedBy { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
