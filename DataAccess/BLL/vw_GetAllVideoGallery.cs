using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllVideoGallery
{
    public int VideoGalleryID { get; set; }

    [StringLength(250)]
    public string VideoTitle { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? VideoDate { get; set; }

    public string? Description { get; set; }

    [StringLength(250)]
    public string? VideoName { get; set; }

    public string? VideoPath { get; set; }

    [StringLength(250)]
    public string? ImageName { get; set; }

    public string? ImagePath { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isActive { get; set; }

    public int? Sequence { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string MediaType { get; set; } = null!;
}
