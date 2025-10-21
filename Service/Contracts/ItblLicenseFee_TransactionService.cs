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
public interface ItblLicenseFee_TransactionService : IDisposable
{
 IEnumerable<tblLicenseFee_Transaction> GettblLicenseFee_Transactions();
IQueryable<tblLicenseFee_Transaction> GettblLicenseFee_Transactions(Expression<Func<tblLicenseFee_Transaction, bool>> where);
tblLicenseFee_Transaction GettblLicenseFee_TransactionById(int id);
void InserttblLicenseFee_Transaction(tblLicenseFee_Transaction objtblLicenseFee_Transaction);
void InsertBulktblLicenseFee_Transaction(IEnumerable<tblLicenseFee_Transaction> objtblLicenseFee_Transaction);
void UpdatetblLicenseFee_Transaction(tblLicenseFee_Transaction objtblLicenseFee_Transaction);
void DeletetblLicenseFee_Transaction(tblLicenseFee_Transaction objtblLicenseFee_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
