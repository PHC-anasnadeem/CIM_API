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
public interface ItblLoginInfoService : IDisposable
{
 IEnumerable<tblLoginInfo> GettblLoginInfos();
IQueryable<tblLoginInfo> GettblLoginInfos(Expression<Func<tblLoginInfo, bool>> where);
tblLoginInfo GettblLoginInfoById(int id);
void InserttblLoginInfo(tblLoginInfo objtblLoginInfo);
void InsertBulktblLoginInfo(IEnumerable<tblLoginInfo> objtblLoginInfo);
void UpdatetblLoginInfo(tblLoginInfo objtblLoginInfo);
void DeletetblLoginInfo(tblLoginInfo objtblLoginInfo);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
