using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("ExecutiveManagement")]
public partial class ExecutiveManagement
{
    [Key]
    public long EM_ID { get; set; }

    public long EM_TitleID { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    [StringLength(250)]
    public string Designation { get; set; } = null!;

    public string? Detail { get; set; }

    public string? ImageURL { get; set; }

    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? Sequence { get; set; }

    public bool? isDeleted { get; set; }

    public long Regional_OfficeID { get; set; }

    public long EM_SubTitleID { get; set; }
}
