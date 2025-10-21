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
public interface ItblHcsp_PreAssessment_TransactionService : IDisposable
{
 IEnumerable<tblHcsp_PreAssessment_Transaction> GettblHcsp_PreAssessment_Transactions();
IQueryable<tblHcsp_PreAssessment_Transaction> GettblHcsp_PreAssessment_Transactions(Expression<Func<tblHcsp_PreAssessment_Transaction, bool>> where);
tblHcsp_PreAssessment_Transaction GettblHcsp_PreAssessment_TransactionById(int id);
void InserttblHcsp_PreAssessment_Transaction(tblHcsp_PreAssessment_Transaction objtblHcsp_PreAssessment_Transaction);
void InsertBulktblHcsp_PreAssessment_Transaction(IEnumerable<tblHcsp_PreAssessment_Transaction> objtblHcsp_PreAssessment_Transaction);
void UpdatetblHcsp_PreAssessment_Transaction(tblHcsp_PreAssessment_Transaction objtblHcsp_PreAssessment_Transaction);
void DeletetblHcsp_PreAssessment_Transaction(tblHcsp_PreAssessment_Transaction objtblHcsp_PreAssessment_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
