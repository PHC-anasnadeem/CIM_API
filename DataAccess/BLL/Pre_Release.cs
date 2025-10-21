using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class Pre_Release
{
    [Key]
    public int Press_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NewsPaper { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Title { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ImagePath { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? image_thumb { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? newsDate { get; set; }
}
