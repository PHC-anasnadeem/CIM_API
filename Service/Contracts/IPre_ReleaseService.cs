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
public interface IPre_ReleaseService : IDisposable
{
 IEnumerable<Pre_Release> GetPre_Releases();
IQueryable<Pre_Release> GetPre_Releases(Expression<Func<Pre_Release, bool>> where);
Pre_Release GetPre_ReleaseById(int id);
void InsertPre_Release(Pre_Release objPre_Release);
void InsertBulkPre_Release(IEnumerable<Pre_Release> objPre_Release);
void UpdatePre_Release(Pre_Release objPre_Release);
void DeletePre_Release(Pre_Release objPre_Release);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
