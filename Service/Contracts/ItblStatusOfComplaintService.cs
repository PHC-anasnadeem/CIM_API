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
public interface ItblStatusOfComplaintService : IDisposable
{
 IEnumerable<tblStatusOfComplaint> GettblStatusOfComplaints();
IQueryable<tblStatusOfComplaint> GettblStatusOfComplaints(Expression<Func<tblStatusOfComplaint, bool>> where);
tblStatusOfComplaint GettblStatusOfComplaintById(int id);
void InserttblStatusOfComplaint(tblStatusOfComplaint objtblStatusOfComplaint);
void InsertBulktblStatusOfComplaint(IEnumerable<tblStatusOfComplaint> objtblStatusOfComplaint);
void UpdatetblStatusOfComplaint(tblStatusOfComplaint objtblStatusOfComplaint);
void DeletetblStatusOfComplaint(tblStatusOfComplaint objtblStatusOfComplaint);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
