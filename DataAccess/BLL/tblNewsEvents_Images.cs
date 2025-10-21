using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblNewsEvents_Images
{
    [Key]
    public int recID { get; set; }

    public int? newsEvents_RecID { get; set; }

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
    public string? imageName { get; set; }

    [StringLength(150)]
    public string? imagePath { get; set; }
}
