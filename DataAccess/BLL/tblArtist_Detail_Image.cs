using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblArtist_Detail_Image
{
    [Key]
    public int recID { get; set; }

    public int? FK_Artist_Detail_ID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? work_Image { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? work_Image_Path { get; set; }

    public bool? is_Active { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? created_Date { get; set; }
}
