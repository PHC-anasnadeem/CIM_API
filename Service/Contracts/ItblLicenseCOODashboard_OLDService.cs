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
public interface ItblLicenseCOODashboard_OLDService : IDisposable
{
 IEnumerable<tblLicenseCOODashboard_OLD> GettblLicenseCOODashboard_OLDs();
IQueryable<tblLicenseCOODashboard_OLD> GettblLicenseCOODashboard_OLDs(Expression<Func<tblLicenseCOODashboard_OLD, bool>> where);
tblLicenseCOODashboard_OLD GettblLicenseCOODashboard_OLDById(int id);
void InserttblLicenseCOODashboard_OLD(tblLicenseCOODashboard_OLD objtblLicenseCOODashboard_OLD);
void InsertBulktblLicenseCOODashboard_OLD(IEnumerable<tblLicenseCOODashboard_OLD> objtblLicenseCOODashboard_OLD);
void UpdatetblLicenseCOODashboard_OLD(tblLicenseCOODashboard_OLD objtblLicenseCOODashboard_OLD);
void DeletetblLicenseCOODashboard_OLD(tblLicenseCOODashboard_OLD objtblLicenseCOODashboard_OLD);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
