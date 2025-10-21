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
public interface ItblQuackRegister_TransactionService : IDisposable
{
 IEnumerable<tblQuackRegister_Transaction> GettblQuackRegister_Transactions();
IQueryable<tblQuackRegister_Transaction> GettblQuackRegister_Transactions(Expression<Func<tblQuackRegister_Transaction, bool>> where);
tblQuackRegister_Transaction GettblQuackRegister_TransactionById(int id);
void InserttblQuackRegister_Transaction(tblQuackRegister_Transaction objtblQuackRegister_Transaction);
void InsertBulktblQuackRegister_Transaction(IEnumerable<tblQuackRegister_Transaction> objtblQuackRegister_Transaction);
void UpdatetblQuackRegister_Transaction(tblQuackRegister_Transaction objtblQuackRegister_Transaction);
void DeletetblQuackRegister_Transaction(tblQuackRegister_Transaction objtblQuackRegister_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
