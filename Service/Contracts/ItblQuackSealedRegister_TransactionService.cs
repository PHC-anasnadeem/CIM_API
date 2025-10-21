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
public interface ItblQuackSealedRegister_TransactionService : IDisposable
{
 IEnumerable<tblQuackSealedRegister_Transaction> GettblQuackSealedRegister_Transactions();
IQueryable<tblQuackSealedRegister_Transaction> GettblQuackSealedRegister_Transactions(Expression<Func<tblQuackSealedRegister_Transaction, bool>> where);
tblQuackSealedRegister_Transaction GettblQuackSealedRegister_TransactionById(int id);
void InserttblQuackSealedRegister_Transaction(tblQuackSealedRegister_Transaction objtblQuackSealedRegister_Transaction);
void InsertBulktblQuackSealedRegister_Transaction(IEnumerable<tblQuackSealedRegister_Transaction> objtblQuackSealedRegister_Transaction);
void UpdatetblQuackSealedRegister_Transaction(tblQuackSealedRegister_Transaction objtblQuackSealedRegister_Transaction);
void DeletetblQuackSealedRegister_Transaction(tblQuackSealedRegister_Transaction objtblQuackSealedRegister_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
