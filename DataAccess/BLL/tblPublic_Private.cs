using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblPublic_Private
{
    [Key]
    public int PKPub_PvtID { get; set; }

    [StringLength(50)]
    public string DataType { get; set; } = null!;
}
