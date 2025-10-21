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
public interface ItblComplaintService : IDisposable
{
 IEnumerable<tblComplaint> GettblComplaints();
IQueryable<tblComplaint> GettblComplaints(Expression<Func<tblComplaint, bool>> where);
tblComplaint GettblComplaintById(int id);
void InserttblComplaint(tblComplaint objtblComplaint);
void InsertBulktblComplaint(IEnumerable<tblComplaint> objtblComplaint);
void UpdatetblComplaint(tblComplaint objtblComplaint);
void DeletetblComplaint(tblComplaint objtblComplaint);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
