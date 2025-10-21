using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class RL_Certificate_Status_Update_7thJan2021
{
    public int isRLCertIssued { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string plCertNo { get; set; } = null!;

    [StringLength(44)]
    [Unicode(false)]
    public string comment { get; set; } = null!;

    public int Hcp_recID { get; set; }
}
