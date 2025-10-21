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
public interface ItblCaseLitigationStage_TransactionService : IDisposable
{
 IEnumerable<tblCaseLitigationStage_Transaction> GettblCaseLitigationStage_Transactions();
IQueryable<tblCaseLitigationStage_Transaction> GettblCaseLitigationStage_Transactions(Expression<Func<tblCaseLitigationStage_Transaction, bool>> where);
tblCaseLitigationStage_Transaction GettblCaseLitigationStage_TransactionById(int id);
void InserttblCaseLitigationStage_Transaction(tblCaseLitigationStage_Transaction objtblCaseLitigationStage_Transaction);
void InsertBulktblCaseLitigationStage_Transaction(IEnumerable<tblCaseLitigationStage_Transaction> objtblCaseLitigationStage_Transaction);
void UpdatetblCaseLitigationStage_Transaction(tblCaseLitigationStage_Transaction objtblCaseLitigationStage_Transaction);
void DeletetblCaseLitigationStage_Transaction(tblCaseLitigationStage_Transaction objtblCaseLitigationStage_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
