using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBoardCommissioner")]
public partial class tblBoardCommissioner
{
    [Key]
    public int recID { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    public int? designation_recID { get; set; }

    public string? Detail { get; set; }

    public string? imageURL { get; set; }

    [StringLength(250)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(250)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? Sequence { get; set; }
}
