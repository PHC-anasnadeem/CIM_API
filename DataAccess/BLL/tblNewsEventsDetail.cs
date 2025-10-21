using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblNewsEventsDetail")]
public partial class tblNewsEventsDetail
{
    [Key]
    public int ID { get; set; }

    public int recID { get; set; }

    public int NewsEventYear { get; set; }

    public int NewsEventMonth { get; set; }

    [StringLength(50)]
    public string NewsEventMonthName { get; set; } = null!;

    public string NewsTitle { get; set; } = null!;

    public string ShortDescription { get; set; } = null!;

    public int isImage { get; set; }

    public string? ImagePath { get; set; }

    [StringLength(50)]
    public string? newsDate { get; set; }

    public string? detailDescription { get; set; }

    public string? mediaTitle { get; set; }
}
