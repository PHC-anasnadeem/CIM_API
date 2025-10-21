using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblQuackDeSealedRequest_Web_Transaction
{
    [Key]
    public int QuackDeSealedTransID { get; set; }

    public int QuackDeSealedID { get; set; }

    public int DistrictID { get; set; }

    public int QuackDeSealedNo { get; set; }

    [StringLength(150)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
