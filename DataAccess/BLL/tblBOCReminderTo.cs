using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCReminderTo")]
public partial class tblBOCReminderTo
{
    [Key]
    public long ReminderToID { get; set; }

    [StringLength(50)]
    public string ReminderToName { get; set; } = null!;

    public long? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public long? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [InverseProperty("ReminderTo")]
    public virtual ICollection<tblBOCDecisionReminder> tblBOCDecisionReminders { get; set; } = new List<tblBOCDecisionReminder>();
}
