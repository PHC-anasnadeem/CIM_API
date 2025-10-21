using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class RL_Certificate_Status_Update_4thFeb2021_
{
    public int ISREGCERTISSUED { get; set; }

    public int ISPLCERTISSUED { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string REGCERTISSUEDATE { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string PLCERTISSUEDATE { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string EDITEDDATE { get; set; } = null!;

    [StringLength(21)]
    [Unicode(false)]
    public string EDITEDBY { get; set; } = null!;

    [StringLength(78)]
    [Unicode(false)]
    public string DataFixationComment { get; set; } = null!;

    public int hcp_recid { get; set; }
}
