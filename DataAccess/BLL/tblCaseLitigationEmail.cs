using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblCaseLitigationEmail")]
public partial class tblCaseLitigationEmail
{
    public int PKLitigationEmailID { get; set; }

    public int FKDirectorateID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string User_Designation { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string User_Email { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? IsDeleted { get; set; }
}
