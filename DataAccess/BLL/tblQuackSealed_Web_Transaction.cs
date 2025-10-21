using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblQuackSealed_Web_Transaction
{
    [Key]
    public int QuackSealedTransID { get; set; }

    public int QuackSealedID { get; set; }

    public int DistrictID { get; set; }

    public int QuackSealedNo { get; set; }

    [StringLength(150)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
