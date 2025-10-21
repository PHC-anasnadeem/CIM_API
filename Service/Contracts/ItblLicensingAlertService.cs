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
public interface ItblLicensingAlertService : IDisposable
{
 IEnumerable<tblLicensingAlert> GettblLicensingAlerts();
IQueryable<tblLicensingAlert> GettblLicensingAlerts(Expression<Func<tblLicensingAlert, bool>> where);
tblLicensingAlert GettblLicensingAlertById(int id);
void InserttblLicensingAlert(tblLicensingAlert objtblLicensingAlert);
void InsertBulktblLicensingAlert(IEnumerable<tblLicensingAlert> objtblLicensingAlert);
void UpdatetblLicensingAlert(tblLicensingAlert objtblLicensingAlert);
void DeletetblLicensingAlert(tblLicensingAlert objtblLicensingAlert);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
