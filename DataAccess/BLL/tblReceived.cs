using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblReceived")]
public partial class tblReceived
{
    public int recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ReceivedStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RegisterNumber { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ReceivedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ReceivedTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? COO_Office_Number { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? LetterNumber { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PackageFrom { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Subject { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? FileHead { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Department { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? DocumentType { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DisposalDate { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? Comment { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? IsDeleted { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SenderDesignation { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SenderName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SenderContactNumber { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Received_Via { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CourierNumber { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? PackageDetail { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Other_FileHead { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Marked_to_Department { get; set; }
}
