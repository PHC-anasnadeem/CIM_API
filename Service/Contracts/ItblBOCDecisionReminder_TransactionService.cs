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
public interface ItblBOCDecisionReminder_TransactionService : IDisposable
{
 IEnumerable<tblBOCDecisionReminder_Transaction> GettblBOCDecisionReminder_Transactions();
IQueryable<tblBOCDecisionReminder_Transaction> GettblBOCDecisionReminder_Transactions(Expression<Func<tblBOCDecisionReminder_Transaction, bool>> where);
tblBOCDecisionReminder_Transaction GettblBOCDecisionReminder_TransactionById(int id);
void InserttblBOCDecisionReminder_Transaction(tblBOCDecisionReminder_Transaction objtblBOCDecisionReminder_Transaction);
void InsertBulktblBOCDecisionReminder_Transaction(IEnumerable<tblBOCDecisionReminder_Transaction> objtblBOCDecisionReminder_Transaction);
void UpdatetblBOCDecisionReminder_Transaction(tblBOCDecisionReminder_Transaction objtblBOCDecisionReminder_Transaction);
void DeletetblBOCDecisionReminder_Transaction(tblBOCDecisionReminder_Transaction objtblBOCDecisionReminder_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
