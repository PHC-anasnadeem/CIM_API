using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblRequestForReg_DeReg_From_PHC_Prod
{
    [Key]
    public int AQC_RequestForReg_DeReg_SEQ { get; set; }

    public string? RegNum { get; set; }

    public int? Final_ID { get; set; }

    public int RequestTypeID { get; set; }

    public int Created_by { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Create_date { get; set; }

    public int Modified_by { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Modified_date { get; set; }

    public bool is_Active { get; set; }

    public string? Comments { get; set; }

    public string? RequestForReg { get; set; }

    public string? RequestForDeReg { get; set; }

    public int? FK_AQC_Request_Status_SEQ { get; set; }
}
