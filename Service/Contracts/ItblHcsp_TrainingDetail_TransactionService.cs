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
public interface ItblHcsp_TrainingDetail_TransactionService : IDisposable
{
 IEnumerable<tblHcsp_TrainingDetail_Transaction> GettblHcsp_TrainingDetail_Transactions();
IQueryable<tblHcsp_TrainingDetail_Transaction> GettblHcsp_TrainingDetail_Transactions(Expression<Func<tblHcsp_TrainingDetail_Transaction, bool>> where);
tblHcsp_TrainingDetail_Transaction GettblHcsp_TrainingDetail_TransactionById(int id);
void InserttblHcsp_TrainingDetail_Transaction(tblHcsp_TrainingDetail_Transaction objtblHcsp_TrainingDetail_Transaction);
void InsertBulktblHcsp_TrainingDetail_Transaction(IEnumerable<tblHcsp_TrainingDetail_Transaction> objtblHcsp_TrainingDetail_Transaction);
void UpdatetblHcsp_TrainingDetail_Transaction(tblHcsp_TrainingDetail_Transaction objtblHcsp_TrainingDetail_Transaction);
void DeletetblHcsp_TrainingDetail_Transaction(tblHcsp_TrainingDetail_Transaction objtblHcsp_TrainingDetail_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
