using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class Reg_Cert_Update_7thJan2022
{
    public int isregCertIssued { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string regCertIssueDate { get; set; } = null!;

    [StringLength(7)]
    [Unicode(false)]
    public string phcregistrationnumber { get; set; } = null!;
}
