using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblLoginDetail")]
public partial class tblLoginDetail
{
    [Key]
    public int PKLoginID { get; set; }

    public int FKRecID { get; set; }

    [StringLength(255)]
    public string LoginID { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime LoginDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string LoginModule { get; set; } = null!;
}
