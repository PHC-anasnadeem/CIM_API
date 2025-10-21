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
public interface ItblHCSP_FieldWorker_TransactionService : IDisposable
{
 IEnumerable<tblHCSP_FieldWorker_Transaction> GettblHCSP_FieldWorker_Transactions();
IQueryable<tblHCSP_FieldWorker_Transaction> GettblHCSP_FieldWorker_Transactions(Expression<Func<tblHCSP_FieldWorker_Transaction, bool>> where);
tblHCSP_FieldWorker_Transaction GettblHCSP_FieldWorker_TransactionById(int id);
void InserttblHCSP_FieldWorker_Transaction(tblHCSP_FieldWorker_Transaction objtblHCSP_FieldWorker_Transaction);
void InsertBulktblHCSP_FieldWorker_Transaction(IEnumerable<tblHCSP_FieldWorker_Transaction> objtblHCSP_FieldWorker_Transaction);
void UpdatetblHCSP_FieldWorker_Transaction(tblHCSP_FieldWorker_Transaction objtblHCSP_FieldWorker_Transaction);
void DeletetblHCSP_FieldWorker_Transaction(tblHCSP_FieldWorker_Transaction objtblHCSP_FieldWorker_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
