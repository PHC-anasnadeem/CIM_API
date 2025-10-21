using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblFileEnteredStatu
{
    [Key]
    public int ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public int NewRegPL { get; set; }

    public int NewRegPLDataEntry { get; set; }

    public int NewUpdateSEList { get; set; }

    public int NewUpdateSEDataEnter { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }
}
