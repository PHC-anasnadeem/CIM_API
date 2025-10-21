using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMSDS_Documents_Detail_Old
{
    [Key]
    public int MSDS_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string MSDS_Title { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? MSDS_Sub_Tile { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? MSDS_Description { get; set; }

    public int MSDS_Sequence { get; set; }

    [StringLength(50)]
    public string MSDS_File_Name { get; set; } = null!;

    [StringLength(100)]
    public string MSDS_File_Path { get; set; } = null!;

    public bool Is_Active { get; set; }

    [StringLength(100)]
    public string? MSDS_Image_Name { get; set; }

    [StringLength(250)]
    public string? MSDS_Image_Path { get; set; }
}
