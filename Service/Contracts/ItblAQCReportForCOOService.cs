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
public interface ItblAQCReportForCOOService : IDisposable
{
 IEnumerable<tblAQCReportForCOO> GettblAQCReportForCOOs();
IQueryable<tblAQCReportForCOO> GettblAQCReportForCOOs(Expression<Func<tblAQCReportForCOO, bool>> where);
tblAQCReportForCOO GettblAQCReportForCOOById(int id);
void InserttblAQCReportForCOO(tblAQCReportForCOO objtblAQCReportForCOO);
void InsertBulktblAQCReportForCOO(IEnumerable<tblAQCReportForCOO> objtblAQCReportForCOO);
void UpdatetblAQCReportForCOO(tblAQCReportForCOO objtblAQCReportForCOO);
void DeletetblAQCReportForCOO(tblAQCReportForCOO objtblAQCReportForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
