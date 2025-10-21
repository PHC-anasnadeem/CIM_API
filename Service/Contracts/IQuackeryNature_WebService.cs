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
public interface IQuackeryNature_WebService : IDisposable
{
 IEnumerable<QuackeryNature_Web> GetQuackeryNature_Webs();
IQueryable<QuackeryNature_Web> GetQuackeryNature_Webs(Expression<Func<QuackeryNature_Web, bool>> where);
QuackeryNature_Web GetQuackeryNature_WebById(int id);
void InsertQuackeryNature_Web(QuackeryNature_Web objQuackeryNature_Web);
void InsertBulkQuackeryNature_Web(IEnumerable<QuackeryNature_Web> objQuackeryNature_Web);
void UpdateQuackeryNature_Web(QuackeryNature_Web objQuackeryNature_Web);
void DeleteQuackeryNature_Web(QuackeryNature_Web objQuackeryNature_Web);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
