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
public interface ItblLegaDirection_TransactionService : IDisposable
{
 IEnumerable<tblLegaDirection_Transaction> GettblLegaDirection_Transactions();
IQueryable<tblLegaDirection_Transaction> GettblLegaDirection_Transactions(Expression<Func<tblLegaDirection_Transaction, bool>> where);
tblLegaDirection_Transaction GettblLegaDirection_TransactionById(int id);
void InserttblLegaDirection_Transaction(tblLegaDirection_Transaction objtblLegaDirection_Transaction);
void InsertBulktblLegaDirection_Transaction(IEnumerable<tblLegaDirection_Transaction> objtblLegaDirection_Transaction);
void UpdatetblLegaDirection_Transaction(tblLegaDirection_Transaction objtblLegaDirection_Transaction);
void DeletetblLegaDirection_Transaction(tblLegaDirection_Transaction objtblLegaDirection_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
