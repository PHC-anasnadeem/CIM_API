using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblLegaDirection_Transaction
{
    public int LegalDirectionsID_Trans { get; set; }

    public int FKCaseLitigationID { get; set; }

    public int FKLegalDirectionsID { get; set; }

    [StringLength(250)]
    public string? Title { get; set; }

    public string? Detail { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DirectionalDate { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
