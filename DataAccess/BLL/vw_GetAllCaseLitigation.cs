using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllCaseLitigation
{
    public int CaseLitigationID { get; set; }

    public int FileNo { get; set; }

    public string? CaseNo { get; set; }

    [StringLength(50)]
    public string CourtName { get; set; } = null!;

    [StringLength(255)]
    public string? District { get; set; }

    [StringLength(500)]
    public string CouncilorName { get; set; } = null!;

    [StringLength(50)]
    public string TehsilDesc { get; set; } = null!;

    [StringLength(50)]
    public string? ReferenceNo { get; set; }

    public int DirectorateID { get; set; }
}
