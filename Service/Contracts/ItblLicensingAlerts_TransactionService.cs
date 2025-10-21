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
public interface ItblLicensingAlerts_TransactionService : IDisposable
{
 IEnumerable<tblLicensingAlerts_Transaction> GettblLicensingAlerts_Transactions();
IQueryable<tblLicensingAlerts_Transaction> GettblLicensingAlerts_Transactions(Expression<Func<tblLicensingAlerts_Transaction, bool>> where);
tblLicensingAlerts_Transaction GettblLicensingAlerts_TransactionById(int id);
void InserttblLicensingAlerts_Transaction(tblLicensingAlerts_Transaction objtblLicensingAlerts_Transaction);
void InsertBulktblLicensingAlerts_Transaction(IEnumerable<tblLicensingAlerts_Transaction> objtblLicensingAlerts_Transaction);
void UpdatetblLicensingAlerts_Transaction(tblLicensingAlerts_Transaction objtblLicensingAlerts_Transaction);
void DeletetblLicensingAlerts_Transaction(tblLicensingAlerts_Transaction objtblLicensingAlerts_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
