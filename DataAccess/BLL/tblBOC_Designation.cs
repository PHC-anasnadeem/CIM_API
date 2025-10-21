using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBOC_Designation
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    public string Designation { get; set; } = null!;
}
