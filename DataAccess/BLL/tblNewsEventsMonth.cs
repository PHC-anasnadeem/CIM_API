using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblNewsEventsMonth")]
public partial class tblNewsEventsMonth
{
    [Key]
    public int ID { get; set; }

    public int NewsEventYear { get; set; }

    public int NewsEventMonth { get; set; }

    [StringLength(50)]
    public string NewsEventMonthName { get; set; } = null!;
}
