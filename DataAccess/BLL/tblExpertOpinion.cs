using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblExpertOpinion")]
public partial class tblExpertOpinion
{
    public int recID { get; set; }

    public int? Complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PresentationBeforeExpertDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ExpertName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Qualification { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Speciality { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ContactNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ConcernedHCE { get; set; }

    public int? Expert_recID { get; set; }
}
