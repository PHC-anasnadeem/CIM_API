using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAttachedScanedDocType")]
public partial class tblAttachedScanedDocType
{
    [Key]
    public int PKID { get; set; }

    public string ScannedDesc { get; set; } = null!;

    public int DirectorateID { get; set; }

    public string? ValueDesc { get; set; }
}
