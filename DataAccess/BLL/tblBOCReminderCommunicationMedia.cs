using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCReminderCommunicationMedia")]
public partial class tblBOCReminderCommunicationMedia
{
    [Key]
    public long ReminderCommunicationMediaID { get; set; }

    [StringLength(50)]
    public string ReminderCommunicationMediaName { get; set; } = null!;

    public bool? isDeleted { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    [InverseProperty("ReminderCommunicationMedia")]
    public virtual ICollection<tblBOCDecisionReminder> tblBOCDecisionReminders { get; set; } = new List<tblBOCDecisionReminder>();
}
