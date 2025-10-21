using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHR_Degree_Title
{
    [Key]
    public int Degree_Title_ID { get; set; }

    [StringLength(50)]
    public string Degree_Title { get; set; } = null!;

    public bool? isDeleted { get; set; }

    [StringLength(50)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }
}
