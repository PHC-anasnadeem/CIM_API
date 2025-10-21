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
public interface ItblPayment_Detail_TransactionService : IDisposable
{
 IEnumerable<tblPayment_Detail_Transaction> GettblPayment_Detail_Transactions();
IQueryable<tblPayment_Detail_Transaction> GettblPayment_Detail_Transactions(Expression<Func<tblPayment_Detail_Transaction, bool>> where);
tblPayment_Detail_Transaction GettblPayment_Detail_TransactionById(int id);
void InserttblPayment_Detail_Transaction(tblPayment_Detail_Transaction objtblPayment_Detail_Transaction);
void InsertBulktblPayment_Detail_Transaction(IEnumerable<tblPayment_Detail_Transaction> objtblPayment_Detail_Transaction);
void UpdatetblPayment_Detail_Transaction(tblPayment_Detail_Transaction objtblPayment_Detail_Transaction);
void DeletetblPayment_Detail_Transaction(tblPayment_Detail_Transaction objtblPayment_Detail_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
