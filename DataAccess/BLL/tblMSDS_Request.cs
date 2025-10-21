using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblMSDS_Request
{
    [Key]
    public int recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? occupation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? registrationNumber { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? telephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mobile { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? email { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    public int? isVerified { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? fileName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? qualification { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? securityCode { get; set; }

    public bool? isDownloaded { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? downloadTime { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CNIC { get; set; }

    public bool isNewRecord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? professionalExpertise { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Download_Document_Type { get; set; }

    public int? FK_MSDS_ID { get; set; }
}
