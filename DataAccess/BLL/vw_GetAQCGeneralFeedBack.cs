using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAQCGeneralFeedBack
{
    public int PKID { get; set; }

    public int FinalID { get; set; }

    public int phcQuackSealID { get; set; }

    [StringLength(255)]
    public string? quackName { get; set; }

    [StringLength(255)]
    public string? Outlet { get; set; }

    [StringLength(100)]
    public string? quackDistrict { get; set; }

    [StringLength(1000)]
    public string? quackClinicAddress { get; set; }

    public string? Name { get; set; }

    public string? ContactNo { get; set; }

    public string? Address { get; set; }

    public string FeedBack { get; set; } = null!;

    public string? subject { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public string? PAddress { get; set; }

    public string PFeedBack { get; set; } = null!;

    public int? isRead { get; set; }

    public int? isActionRequired { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? ActionStatus { get; set; }

    public string ActionFeedBackDesc { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Read_ActionDate { get; set; }

    public string? ActionComments { get; set; }

    public int? CategoryType { get; set; }

    [StringLength(37)]
    [Unicode(false)]
    public string TypeDesc { get; set; } = null!;

    public int iSealedBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SealedBy { get; set; }
}
