using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class Reg_Cert_Update_3rdJan2022
{
    public int isregcertissued { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string regcertissuedate { get; set; } = null!;

    public int isdeleted { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string phcregistrationnumber { get; set; } = null!;
}
