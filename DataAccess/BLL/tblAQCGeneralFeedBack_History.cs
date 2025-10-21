using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblAQCGeneralFeedBack_History
{
    [Key]
    public int PKID { get; set; }

    public int phcQuackSealID { get; set; }

    public int FinalID { get; set; }

    public string? Name { get; set; }

    public string? ContactNo { get; set; }

    public string FeedBack { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public string? Address { get; set; }

    public string? Subject { get; set; }

    public int? isFromPWS { get; set; }

    public int? isRead { get; set; }

    public int? isActionRequired { get; set; }

    public string? ActionComments { get; set; }

    public int? CategoryType { get; set; }

    public int? Read_ActionBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Read_ActionDate { get; set; }

    public int FK_tblAQCGeneralFeedBack_PKID { get; set; }
}
