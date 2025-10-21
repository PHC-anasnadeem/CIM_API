using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tbl_CensusMapPWS
{
    [Key]
    public int PKID { get; set; }

    public string UserName { get; set; } = null!;

    public int FinalID { get; set; }

    [StringLength(50)]
    public string PHCReg_Num { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }
}
