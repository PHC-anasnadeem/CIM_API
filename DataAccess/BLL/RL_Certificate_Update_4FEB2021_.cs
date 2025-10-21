using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class RL_Certificate_Update_4FEB2021_
{
    public int ISPLCERTISSUED { get; set; }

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
