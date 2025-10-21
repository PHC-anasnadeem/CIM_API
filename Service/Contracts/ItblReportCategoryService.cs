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
public interface ItblReportCategoryService : IDisposable
{
 IEnumerable<tblReportCategory> GettblReportCategorys();
IQueryable<tblReportCategory> GettblReportCategorys(Expression<Func<tblReportCategory, bool>> where);
tblReportCategory GettblReportCategoryById(int id);
void InserttblReportCategory(tblReportCategory objtblReportCategory);
void InsertBulktblReportCategory(IEnumerable<tblReportCategory> objtblReportCategory);
void UpdatetblReportCategory(tblReportCategory objtblReportCategory);
void DeletetblReportCategory(tblReportCategory objtblReportCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
