using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCG_Verified_Code_List
{
    [Key]
    public int verified_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string verified_description { get; set; } = null!;

    public bool isActive { get; set; }
}
