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
public interface ItblComplaintSourceInProcessService : IDisposable
{
 IEnumerable<tblComplaintSourceInProcess> GettblComplaintSourceInProcesss();
IQueryable<tblComplaintSourceInProcess> GettblComplaintSourceInProcesss(Expression<Func<tblComplaintSourceInProcess, bool>> where);
tblComplaintSourceInProcess GettblComplaintSourceInProcessById(int id);
void InserttblComplaintSourceInProcess(tblComplaintSourceInProcess objtblComplaintSourceInProcess);
void InsertBulktblComplaintSourceInProcess(IEnumerable<tblComplaintSourceInProcess> objtblComplaintSourceInProcess);
void UpdatetblComplaintSourceInProcess(tblComplaintSourceInProcess objtblComplaintSourceInProcess);
void DeletetblComplaintSourceInProcess(tblComplaintSourceInProcess objtblComplaintSourceInProcess);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
