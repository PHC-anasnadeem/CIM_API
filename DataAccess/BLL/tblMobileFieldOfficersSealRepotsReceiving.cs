using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileFieldOfficersSealRepotsReceiving")]
public partial class tblMobileFieldOfficersSealRepotsReceiving
{
    [Key]
    public int PKID { get; set; }

    public int FinalID { get; set; }

    public int PlanID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ReceivedDate { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public string? Comments { get; set; }
}
