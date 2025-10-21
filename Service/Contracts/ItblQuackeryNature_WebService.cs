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
public interface ItblQuackeryNature_WebService : IDisposable
{
 IEnumerable<tblQuackeryNature_Web> GettblQuackeryNature_Webs();
IQueryable<tblQuackeryNature_Web> GettblQuackeryNature_Webs(Expression<Func<tblQuackeryNature_Web, bool>> where);
tblQuackeryNature_Web GettblQuackeryNature_WebById(int id);
void InserttblQuackeryNature_Web(tblQuackeryNature_Web objtblQuackeryNature_Web);
void InsertBulktblQuackeryNature_Web(IEnumerable<tblQuackeryNature_Web> objtblQuackeryNature_Web);
void UpdatetblQuackeryNature_Web(tblQuackeryNature_Web objtblQuackeryNature_Web);
void DeletetblQuackeryNature_Web(tblQuackeryNature_Web objtblQuackeryNature_Web);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
