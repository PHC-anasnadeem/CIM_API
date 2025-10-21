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
public interface ItblAQCReportingStatuService : IDisposable
{
 IEnumerable<tblAQCReportingStatu> GettblAQCReportingStatus();
IQueryable<tblAQCReportingStatu> GettblAQCReportingStatus(Expression<Func<tblAQCReportingStatu, bool>> where);
tblAQCReportingStatu GettblAQCReportingStatuById(int id);
void InserttblAQCReportingStatu(tblAQCReportingStatu objtblAQCReportingStatu);
void InsertBulktblAQCReportingStatu(IEnumerable<tblAQCReportingStatu> objtblAQCReportingStatu);
void UpdatetblAQCReportingStatu(tblAQCReportingStatu objtblAQCReportingStatu);
void DeletetblAQCReportingStatu(tblAQCReportingStatu objtblAQCReportingStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
