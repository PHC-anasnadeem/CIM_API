using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblPress_Release
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? NewsPaper { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Image { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Image_Thumb { get; set; }

    public DateOnly? NewsDate { get; set; }

    [Unicode(false)]
    public string? NewsDescription { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? OtherSource { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NewsPageNumber { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Short_Description { get; set; }

    [Unicode(false)]
    public string? Detail_Description { get; set; }
}
