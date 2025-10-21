using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBOCDecisionReminder_Transaction
{
    [Key]
    public long BOCDecisionReminderID_Trans { get; set; }

    public long BOCDecisionReminderID { get; set; }

    public int? BOCDecisionID { get; set; }

    public long ReminderToID { get; set; }

    public long ReminderCommunicationMediaID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ReminderDate { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NextReminderDate { get; set; }

    public bool? isAlert { get; set; }
}
