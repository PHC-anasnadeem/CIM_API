using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblNewsEvent
{
    [Key]
    public int recID { get; set; }

    [StringLength(250)]
    public string? newsTitle { get; set; }

    [StringLength(500)]
    public string? shortDescription { get; set; }

    public string? detailDescription { get; set; }

    public bool? isImage { get; set; }

    [StringLength(250)]
    public string? newsType { get; set; }

    [StringLength(50)]
    public string? newsDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? newsDistrict { get; set; }

    [StringLength(250)]
    public string? mediaTitle { get; set; }

    public bool? isTicker { get; set; }
}
