using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMessage")]
public partial class tblMessage
{
    [Key]
    public int msg_RecID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? LoginID { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? toEmail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ccEmail { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? bccEmail { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? fromEmail { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Subject { get; set; }

    [Unicode(false)]
    public string? msgDetail { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? msgDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? isViewed { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? callerDistrict { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? myEmail { get; set; }

    public int? copyOf_msgRecID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? contact_Name { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? contact_Telephone { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? contact_Address { get; set; }

    public int? msgReplyID { get; set; }

    public int? Dept_ID { get; set; }

    public bool isDisable { get; set; }
}
