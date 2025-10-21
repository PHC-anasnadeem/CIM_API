using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMSDS_Document_Detail
{
    [Key]
    public int Document_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Document_Category { get; set; }

    [StringLength(500)]
    public string? File_Path { get; set; }

    public bool Is_Active { get; set; }
}
