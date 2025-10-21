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
public interface ItblComplaints_LockService : IDisposable
{
 IEnumerable<tblComplaints_Lock> GettblComplaints_Locks();
IQueryable<tblComplaints_Lock> GettblComplaints_Locks(Expression<Func<tblComplaints_Lock, bool>> where);
tblComplaints_Lock GettblComplaints_LockById(int id);
void InserttblComplaints_Lock(tblComplaints_Lock objtblComplaints_Lock);
void InsertBulktblComplaints_Lock(IEnumerable<tblComplaints_Lock> objtblComplaints_Lock);
void UpdatetblComplaints_Lock(tblComplaints_Lock objtblComplaints_Lock);
void DeletetblComplaints_Lock(tblComplaints_Lock objtblComplaints_Lock);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
