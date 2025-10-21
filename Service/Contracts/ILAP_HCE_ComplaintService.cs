using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ILAP_HCE_ComplaintService : IDisposable
{
 IEnumerable<LAP_HCE_Complaint> GetLAP_HCE_Complaints();
IQueryable<LAP_HCE_Complaint> GetLAP_HCE_Complaints(Expression<Func<LAP_HCE_Complaint, bool>> where);
LAP_HCE_Complaint GetLAP_HCE_ComplaintById(int id);
void InsertLAP_HCE_Complaint(LAP_HCE_Complaint objLAP_HCE_Complaint);
void InsertBulkLAP_HCE_Complaint(IEnumerable<LAP_HCE_Complaint> objLAP_HCE_Complaint);
void UpdateLAP_HCE_Complaint(LAP_HCE_Complaint objLAP_HCE_Complaint);
void DeleteLAP_HCE_Complaint(LAP_HCE_Complaint objLAP_HCE_Complaint);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
