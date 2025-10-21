using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCSP_Council_Type
{
    [Key]
    public int HCSPCouncilTypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Council_Name { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Council_Type_Desc { get; set; } = null!;

    public bool isDeleted { get; set; }
}
