using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class RL_Certificate_Status_Update_6thSep2021
{
    [StringLength(7)]
    [Unicode(false)]
    public string phcRegistrationNumber { get; set; } = null!;

    [StringLength(9)]
    [Unicode(false)]
    public string rlCertIssueDate { get; set; } = null!;

    [StringLength(9)]
    [Unicode(false)]
    public string rlCertExpiryDate { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string phcRegularLicensedNumber { get; set; } = null!;
}
