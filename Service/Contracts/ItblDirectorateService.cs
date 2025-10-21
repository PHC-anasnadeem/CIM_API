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
public interface ItblDirectorateService : IDisposable
{
 IEnumerable<tblDirectorate> GettblDirectorates();
IQueryable<tblDirectorate> GettblDirectorates(Expression<Func<tblDirectorate, bool>> where);
tblDirectorate GettblDirectorateById(int id);
void InserttblDirectorate(tblDirectorate objtblDirectorate);
void InsertBulktblDirectorate(IEnumerable<tblDirectorate> objtblDirectorate);
void UpdatetblDirectorate(tblDirectorate objtblDirectorate);
void DeletetblDirectorate(tblDirectorate objtblDirectorate);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
