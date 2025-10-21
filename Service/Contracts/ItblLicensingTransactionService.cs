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
public interface ItblLicensingTransactionService : IDisposable
{
 IEnumerable<tblLicensingTransaction> GettblLicensingTransactions();
IQueryable<tblLicensingTransaction> GettblLicensingTransactions(Expression<Func<tblLicensingTransaction, bool>> where);
tblLicensingTransaction GettblLicensingTransactionById(int id);
void InserttblLicensingTransaction(tblLicensingTransaction objtblLicensingTransaction);
void InsertBulktblLicensingTransaction(IEnumerable<tblLicensingTransaction> objtblLicensingTransaction);
void UpdatetblLicensingTransaction(tblLicensingTransaction objtblLicensingTransaction);
void DeletetblLicensingTransaction(tblLicensingTransaction objtblLicensingTransaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
