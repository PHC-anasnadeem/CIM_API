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
public interface ItblDEONameService : IDisposable
{
 IEnumerable<tblDEOName> GettblDEONames();
IQueryable<tblDEOName> GettblDEONames(Expression<Func<tblDEOName, bool>> where);
tblDEOName GettblDEONameById(int id);
void InserttblDEOName(tblDEOName objtblDEOName);
void InsertBulktblDEOName(IEnumerable<tblDEOName> objtblDEOName);
void UpdatetblDEOName(tblDEOName objtblDEOName);
void DeletetblDEOName(tblDEOName objtblDEOName);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
