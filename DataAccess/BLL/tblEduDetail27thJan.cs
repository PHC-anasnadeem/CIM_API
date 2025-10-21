using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblEduDetail27thJan
{
    public int jobApplication_recID { get; set; }

    [StringLength(150)]
    public string? qualification { get; set; }
}
