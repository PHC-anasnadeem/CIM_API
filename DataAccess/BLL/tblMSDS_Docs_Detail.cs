using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblMSDS_Docs_Detail
{
    public int MSDS_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string MSDS_Cat_Type { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? MSDS_Cat_Sub_Type { get; set; }

    [StringLength(250)]
    public string? MSDS_Title { get; set; }

    [StringLength(1000)]
    public string? MSDS_Description { get; set; }

    public int MSDS_Sequence { get; set; }

    [StringLength(150)]
    public string? MSDS_File_Name { get; set; }

    public bool Is_Active { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? MSDS_File_Path { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MSDS_Image_Name { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? MSDS_Image_Path { get; set; }
}
