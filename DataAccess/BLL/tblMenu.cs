using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMenu")]
public partial class tblMenu
{
    [Key]
    public int MenuID { get; set; }

    [StringLength(50)]
    public string MenuName { get; set; } = null!;

    public string MenuURL { get; set; } = null!;

    public bool IsActive { get; set; }

    public int ModuleID { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? seqNo { get; set; }
}
