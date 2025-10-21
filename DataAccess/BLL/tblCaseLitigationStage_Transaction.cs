using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblCaseLitigationStage_Transaction
{
    [Key]
    public long PKCaseLitigationStage_TransID { get; set; }

    public int FKCaseLitigationStageID { get; set; }

    public int CaseLitigationID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NextDate { get; set; }

    public int StageID { get; set; }

    public string? Remarks { get; set; }

    public string? DocumentPath { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
