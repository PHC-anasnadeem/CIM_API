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
public interface ItblComplaintSourceService : IDisposable
{
 IEnumerable<tblComplaintSource> GettblComplaintSources();
IQueryable<tblComplaintSource> GettblComplaintSources(Expression<Func<tblComplaintSource, bool>> where);
tblComplaintSource GettblComplaintSourceById(int id);
void InserttblComplaintSource(tblComplaintSource objtblComplaintSource);
void InsertBulktblComplaintSource(IEnumerable<tblComplaintSource> objtblComplaintSource);
void UpdatetblComplaintSource(tblComplaintSource objtblComplaintSource);
void DeletetblComplaintSource(tblComplaintSource objtblComplaintSource);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
