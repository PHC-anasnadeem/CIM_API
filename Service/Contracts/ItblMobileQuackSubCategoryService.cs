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
public interface ItblMobileQuackSubCategoryService : IDisposable
{
 IEnumerable<tblMobileQuackSubCategory> GettblMobileQuackSubCategorys();
IQueryable<tblMobileQuackSubCategory> GettblMobileQuackSubCategorys(Expression<Func<tblMobileQuackSubCategory, bool>> where);
tblMobileQuackSubCategory GettblMobileQuackSubCategoryById(int id);
void InserttblMobileQuackSubCategory(tblMobileQuackSubCategory objtblMobileQuackSubCategory);
void InsertBulktblMobileQuackSubCategory(IEnumerable<tblMobileQuackSubCategory> objtblMobileQuackSubCategory);
void UpdatetblMobileQuackSubCategory(tblMobileQuackSubCategory objtblMobileQuackSubCategory);
void DeletetblMobileQuackSubCategory(tblMobileQuackSubCategory objtblMobileQuackSubCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
