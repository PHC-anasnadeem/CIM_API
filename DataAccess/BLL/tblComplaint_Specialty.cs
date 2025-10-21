using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblComplaint_Specialty
{
    public int recID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? complaint_Specialty { get; set; }
}
