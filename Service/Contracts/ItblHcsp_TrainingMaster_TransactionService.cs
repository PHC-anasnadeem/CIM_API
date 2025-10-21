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
public interface ItblHcsp_TrainingMaster_TransactionService : IDisposable
{
 IEnumerable<tblHcsp_TrainingMaster_Transaction> GettblHcsp_TrainingMaster_Transactions();
IQueryable<tblHcsp_TrainingMaster_Transaction> GettblHcsp_TrainingMaster_Transactions(Expression<Func<tblHcsp_TrainingMaster_Transaction, bool>> where);
tblHcsp_TrainingMaster_Transaction GettblHcsp_TrainingMaster_TransactionById(int id);
void InserttblHcsp_TrainingMaster_Transaction(tblHcsp_TrainingMaster_Transaction objtblHcsp_TrainingMaster_Transaction);
void InsertBulktblHcsp_TrainingMaster_Transaction(IEnumerable<tblHcsp_TrainingMaster_Transaction> objtblHcsp_TrainingMaster_Transaction);
void UpdatetblHcsp_TrainingMaster_Transaction(tblHcsp_TrainingMaster_Transaction objtblHcsp_TrainingMaster_Transaction);
void DeletetblHcsp_TrainingMaster_Transaction(tblHcsp_TrainingMaster_Transaction objtblHcsp_TrainingMaster_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
