using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_complaints_basic_info
{
    public int ComplaintUID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(8000)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? File_Date { get; set; }

    [StringLength(8000)]
    [Unicode(false)]
    public string? Complaint_Source { get; set; }

    [Unicode(false)]
    public string? Gist_of_Complaint { get; set; }

    [Unicode(false)]
    public string? Nature_Of_Harm { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Date_Of_Problem { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Patient_Alive { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string Patient_Disabled { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Status_date { get; set; }

    [Unicode(false)]
    public string? Decription { get; set; }
}
