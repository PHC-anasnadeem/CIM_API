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
public interface ItblMobileQuackCategoryService : IDisposable
{
 IEnumerable<tblMobileQuackCategory> GettblMobileQuackCategorys();
IQueryable<tblMobileQuackCategory> GettblMobileQuackCategorys(Expression<Func<tblMobileQuackCategory, bool>> where);
tblMobileQuackCategory GettblMobileQuackCategoryById(int id);
void InserttblMobileQuackCategory(tblMobileQuackCategory objtblMobileQuackCategory);
void InsertBulktblMobileQuackCategory(IEnumerable<tblMobileQuackCategory> objtblMobileQuackCategory);
void UpdatetblMobileQuackCategory(tblMobileQuackCategory objtblMobileQuackCategory);
void DeletetblMobileQuackCategory(tblMobileQuackCategory objtblMobileQuackCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
