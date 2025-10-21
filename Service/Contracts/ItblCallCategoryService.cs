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
public interface ItblCallCategoryService : IDisposable
{
 IEnumerable<tblCallCategory> GettblCallCategorys();
IQueryable<tblCallCategory> GettblCallCategorys(Expression<Func<tblCallCategory, bool>> where);
tblCallCategory GettblCallCategoryById(int id);
void InserttblCallCategory(tblCallCategory objtblCallCategory);
void InsertBulktblCallCategory(IEnumerable<tblCallCategory> objtblCallCategory);
void UpdatetblCallCategory(tblCallCategory objtblCallCategory);
void DeletetblCallCategory(tblCallCategory objtblCallCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
