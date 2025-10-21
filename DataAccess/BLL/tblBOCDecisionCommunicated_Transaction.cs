using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBOCDecisionCommunicated_Transaction
{
    [Key]
    public int BOCDecisionCommunicationID_Trans { get; set; }

    public int BOCDecisionCommunicationID { get; set; }

    public int BOCDecisionID { get; set; }

    public long PartyID { get; set; }

    [StringLength(50)]
    public string Media { get; set; } = null!;

    [StringLength(50)]
    public string? TrackerNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CommunicationDate { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }
}
