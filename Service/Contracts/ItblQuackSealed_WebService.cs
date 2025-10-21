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
public interface ItblQuackSealed_WebService : IDisposable
{
 IEnumerable<tblQuackSealed_Web> GettblQuackSealed_Webs();
IQueryable<tblQuackSealed_Web> GettblQuackSealed_Webs(Expression<Func<tblQuackSealed_Web, bool>> where);
tblQuackSealed_Web GettblQuackSealed_WebById(int id);
void InserttblQuackSealed_Web(tblQuackSealed_Web objtblQuackSealed_Web);
void InsertBulktblQuackSealed_Web(IEnumerable<tblQuackSealed_Web> objtblQuackSealed_Web);
void UpdatetblQuackSealed_Web(tblQuackSealed_Web objtblQuackSealed_Web);
void DeletetblQuackSealed_Web(tblQuackSealed_Web objtblQuackSealed_Web);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
