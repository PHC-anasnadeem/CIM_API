using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class PL_Cert_Update_7thJan2022_B5
{
    public int isPLCertIssued { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string plCertIssueDate { get; set; } = null!;

    public int isdeleted { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string phcregistrationnumber { get; set; } = null!;
}
