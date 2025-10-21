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
public interface ItblLicensePayments_TransactionService : IDisposable
{
 IEnumerable<tblLicensePayments_Transaction> GettblLicensePayments_Transactions();
IQueryable<tblLicensePayments_Transaction> GettblLicensePayments_Transactions(Expression<Func<tblLicensePayments_Transaction, bool>> where);
tblLicensePayments_Transaction GettblLicensePayments_TransactionById(int id);
void InserttblLicensePayments_Transaction(tblLicensePayments_Transaction objtblLicensePayments_Transaction);
void InsertBulktblLicensePayments_Transaction(IEnumerable<tblLicensePayments_Transaction> objtblLicensePayments_Transaction);
void UpdatetblLicensePayments_Transaction(tblLicensePayments_Transaction objtblLicensePayments_Transaction);
void DeletetblLicensePayments_Transaction(tblLicensePayments_Transaction objtblLicensePayments_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
