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
public interface IPWS_5863Service : IDisposable
{
 IEnumerable<PWS_5863> GetPWS_5863s();
IQueryable<PWS_5863> GetPWS_5863s(Expression<Func<PWS_5863, bool>> where);
PWS_5863 GetPWS_5863ById(int id);
void InsertPWS_5863(PWS_5863 objPWS_5863);
void InsertBulkPWS_5863(IEnumerable<PWS_5863> objPWS_5863);
void UpdatePWS_5863(PWS_5863 objPWS_5863);
void DeletePWS_5863(PWS_5863 objPWS_5863);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
