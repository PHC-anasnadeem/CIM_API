using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMSDS_Downloaded_Documents_Detail
{
    [Key]
    public int Download_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Download_Document { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Download_Document_Language { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Download_Time { get; set; }
}
