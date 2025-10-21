using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class HCEFileReceivedCount_Transaction
{
    [Key]
    public int ID { get; set; }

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
