using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBOCCommunicationParty")]
public partial class tblBOCCommunicationParty
{
    [Key]
    public long PartyID { get; set; }

    [StringLength(500)]
    public string PartyName { get; set; } = null!;

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }

    [InverseProperty("Party")]
    public virtual ICollection<tblBOCDecisionCommunicated> tblBOCDecisionCommunicateds { get; set; } = new List<tblBOCDecisionCommunicated>();
}
