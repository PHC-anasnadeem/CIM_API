using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileUserRole")]
public partial class tblMobileUserRole
{
    [Key]
    public int PKID { get; set; }

    public int MobileUserPKID { get; set; }

    public int MobileRolePKID { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? UpdatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public int? isActive { get; set; }
}
