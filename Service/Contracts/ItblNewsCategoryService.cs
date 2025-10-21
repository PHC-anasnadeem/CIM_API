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
public interface ItblNewsCategoryService : IDisposable
{
 IEnumerable<tblNewsCategory> GettblNewsCategorys();
IQueryable<tblNewsCategory> GettblNewsCategorys(Expression<Func<tblNewsCategory, bool>> where);
tblNewsCategory GettblNewsCategoryById(int id);
void InserttblNewsCategory(tblNewsCategory objtblNewsCategory);
void InsertBulktblNewsCategory(IEnumerable<tblNewsCategory> objtblNewsCategory);
void UpdatetblNewsCategory(tblNewsCategory objtblNewsCategory);
void DeletetblNewsCategory(tblNewsCategory objtblNewsCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
