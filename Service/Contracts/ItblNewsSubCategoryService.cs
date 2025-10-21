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
public interface ItblNewsSubCategoryService : IDisposable
{
 IEnumerable<tblNewsSubCategory> GettblNewsSubCategorys();
IQueryable<tblNewsSubCategory> GettblNewsSubCategorys(Expression<Func<tblNewsSubCategory, bool>> where);
tblNewsSubCategory GettblNewsSubCategoryById(int id);
void InserttblNewsSubCategory(tblNewsSubCategory objtblNewsSubCategory);
void InsertBulktblNewsSubCategory(IEnumerable<tblNewsSubCategory> objtblNewsSubCategory);
void UpdatetblNewsSubCategory(tblNewsSubCategory objtblNewsSubCategory);
void DeletetblNewsSubCategory(tblNewsSubCategory objtblNewsSubCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
