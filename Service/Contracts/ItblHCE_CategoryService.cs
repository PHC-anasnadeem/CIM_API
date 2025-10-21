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
public interface ItblHCE_CategoryService : IDisposable
{
 IEnumerable<tblHCE_Category> GettblHCE_Categorys();
IQueryable<tblHCE_Category> GettblHCE_Categorys(Expression<Func<tblHCE_Category, bool>> where);
tblHCE_Category GettblHCE_CategoryById(int id);
void InserttblHCE_Category(tblHCE_Category objtblHCE_Category);
void InsertBulktblHCE_Category(IEnumerable<tblHCE_Category> objtblHCE_Category);
void UpdatetblHCE_Category(tblHCE_Category objtblHCE_Category);
void DeletetblHCE_Category(tblHCE_Category objtblHCE_Category);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
