using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblComplaintRecommendation")]
public partial class tblComplaintRecommendation
{
    [Key]
    public int recID { get; set; }

    public int? Complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ComplaintDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ExpertName_1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ExpertName_2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ExpertName_3 { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? ExpertRecommendation { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? ComplaintDirectorRecommendation { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? CSC_Decision { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
