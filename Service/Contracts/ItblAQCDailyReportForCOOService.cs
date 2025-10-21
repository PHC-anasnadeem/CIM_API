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
public interface ItblAQCDailyReportForCOOService : IDisposable
{
 IEnumerable<tblAQCDailyReportForCOO> GettblAQCDailyReportForCOOs();
IQueryable<tblAQCDailyReportForCOO> GettblAQCDailyReportForCOOs(Expression<Func<tblAQCDailyReportForCOO, bool>> where);
tblAQCDailyReportForCOO GettblAQCDailyReportForCOOById(int id);
void InserttblAQCDailyReportForCOO(tblAQCDailyReportForCOO objtblAQCDailyReportForCOO);
void InsertBulktblAQCDailyReportForCOO(IEnumerable<tblAQCDailyReportForCOO> objtblAQCDailyReportForCOO);
void UpdatetblAQCDailyReportForCOO(tblAQCDailyReportForCOO objtblAQCDailyReportForCOO);
void DeletetblAQCDailyReportForCOO(tblAQCDailyReportForCOO objtblAQCDailyReportForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
