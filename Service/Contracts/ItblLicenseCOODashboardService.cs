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
public interface ItblLicenseCOODashboardService : IDisposable
{
 IEnumerable<tblLicenseCOODashboard> GettblLicenseCOODashboards();
IQueryable<tblLicenseCOODashboard> GettblLicenseCOODashboards(Expression<Func<tblLicenseCOODashboard, bool>> where);
tblLicenseCOODashboard GettblLicenseCOODashboardById(int id);
void InserttblLicenseCOODashboard(tblLicenseCOODashboard objtblLicenseCOODashboard);
void InsertBulktblLicenseCOODashboard(IEnumerable<tblLicenseCOODashboard> objtblLicenseCOODashboard);
void UpdatetblLicenseCOODashboard(tblLicenseCOODashboard objtblLicenseCOODashboard);
void DeletetblLicenseCOODashboard(tblLicenseCOODashboard objtblLicenseCOODashboard);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
