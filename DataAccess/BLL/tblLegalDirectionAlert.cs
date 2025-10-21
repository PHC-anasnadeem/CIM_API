using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblLegalDirectionAlert")]
public partial class tblLegalDirectionAlert
{
    [Key]
    public int LegalDirections_AlertID { get; set; }

    public int FKCaseLitigationID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AlertDate { get; set; }

    [StringLength(50)]
    public string? DirectionStatus { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    [StringLength(250)]
    public string? AlertTitle { get; set; }
}
