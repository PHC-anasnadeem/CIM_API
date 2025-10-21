using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCSP_FieldWorker_Transaction
{
    [Key]
    public long WorkerFieldTransactionID { get; set; }

    [StringLength(250)]
    public string PersonName { get; set; } = null!;

    [StringLength(50)]
    public string Ditrict { get; set; } = null!;

    [StringLength(50)]
    public string ContactNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime FieldEntryDate { get; set; }

    public long? Cat_I_PL { get; set; }

    public long? Cat_II_PL { get; set; }

    public long? GP_PL { get; set; }

    public long? Dental_PL { get; set; }

    public long? Lab_PL { get; set; }

    public long? Collection_Center_PL { get; set; }

    public long? Homoeo_PL { get; set; }

    public long? Hakim_PL { get; set; }

    public long? Maternity_PL { get; set; }

    public long? Cat_I_Reg { get; set; }

    public long? Cat_II_Reg { get; set; }

    public long? GP_Reg { get; set; }

    public long? Dental_Reg { get; set; }

    public long? Lab_Reg { get; set; }

    public long? Collection_Center_Reg { get; set; }

    public long? Homoeo_Reg { get; set; }

    public long? Hakim_Reg { get; set; }

    public long? Maternity_Reg { get; set; }

    public string? Remarks { get; set; }

    [StringLength(50)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    [StringLength(50)]
    public string? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    public long? WorkerFieldID { get; set; }
}
