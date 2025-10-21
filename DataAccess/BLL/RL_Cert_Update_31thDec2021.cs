using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class RL_Cert_Update_31thDec2021
{
    public int isRLCertIssued { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string rlcertissuedate { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string rlCertExpiryDate { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string rlCertNo { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string phcRegularLicensedNumber { get; set; } = null!;

    public int isdeleted { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string phcregistrationnumber { get; set; } = null!;
}
