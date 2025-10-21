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
public interface ItblBOCDecision_TransactionService : IDisposable
{
 IEnumerable<tblBOCDecision_Transaction> GettblBOCDecision_Transactions();
IQueryable<tblBOCDecision_Transaction> GettblBOCDecision_Transactions(Expression<Func<tblBOCDecision_Transaction, bool>> where);
tblBOCDecision_Transaction GettblBOCDecision_TransactionById(int id);
void InserttblBOCDecision_Transaction(tblBOCDecision_Transaction objtblBOCDecision_Transaction);
void InsertBulktblBOCDecision_Transaction(IEnumerable<tblBOCDecision_Transaction> objtblBOCDecision_Transaction);
void UpdatetblBOCDecision_Transaction(tblBOCDecision_Transaction objtblBOCDecision_Transaction);
void DeletetblBOCDecision_Transaction(tblBOCDecision_Transaction objtblBOCDecision_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
