using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblQuackActionType")]
public partial class tblQuackActionType
{
    [Key]
    public int PKActionTypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string actionTypeDesc { get; set; } = null!;

    public bool isDeleted { get; set; }
}
