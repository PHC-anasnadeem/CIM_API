using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblAQCDailyActivityReport")]
public partial class tblAQCDailyActivityReport
{
    [Key]
    public int PKID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime VisitDate { get; set; }

    [Unicode(false)]
    public string TeamMembers { get; set; } = null!;

    public int? District { get; set; }

    public int? FS_GeneralQuack { get; set; }

    public int? FS_Dentistry { get; set; }

    public int? FS_Homeopathic { get; set; }

    public int? FS_Tibb { get; set; }

    public int? FS_MedicalStore { get; set; }

    public int? FS_Laboratory { get; set; }

    public int? FS_MaternityHome { get; set; }

    public int? FS_BoneSetter { get; set; }

    public int? CS_GeneralQuack { get; set; }

    public int? CS_Dentistry { get; set; }

    public int? CS_Homeopathic { get; set; }

    public int? CS_Tibb { get; set; }

    public int? CS_MedicalStore { get; set; }

    public int? CS_Laboratory { get; set; }

    public int? CS_MaternityHome { get; set; }

    public int? CS_BoneSetter { get; set; }

    public int? NS_PermanentlyClosed { get; set; }

    public int? NS_FoundLegitimate { get; set; }

    public int? NS_ShiftedToAnotherPlace { get; set; }

    public int? NS_DoesNotExist { get; set; }

    public int? NS_ConvertedToOtherBusiness { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? CS_SealedByOtherAuthority { get; set; }

    public int? Fir_Registered { get; set; }

    public int? NS_FoundDublicate { get; set; }

    public int? NS_RegistrationDocumentAlreadySend { get; set; }

    public int? NS_MarkWithSurveillanceNoQuackeryFound { get; set; }
}
