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
public interface ItblHCEComplaintService : IDisposable
{
 IEnumerable<tblHCEComplaint> GettblHCEComplaints();
IQueryable<tblHCEComplaint> GettblHCEComplaints(Expression<Func<tblHCEComplaint, bool>> where);
tblHCEComplaint GettblHCEComplaintById(int id);
void InserttblHCEComplaint(tblHCEComplaint objtblHCEComplaint);
void InsertBulktblHCEComplaint(IEnumerable<tblHCEComplaint> objtblHCEComplaint);
void UpdatetblHCEComplaint(tblHCEComplaint objtblHCEComplaint);
void DeletetblHCEComplaint(tblHCEComplaint objtblHCEComplaint);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
