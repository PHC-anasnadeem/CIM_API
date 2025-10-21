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
public interface IVerifyByFinanceService : IDisposable
{
 IEnumerable<VerifyByFinance> GetVerifyByFinances();
IQueryable<VerifyByFinance> GetVerifyByFinances(Expression<Func<VerifyByFinance, bool>> where);
VerifyByFinance GetVerifyByFinanceById(int id);
void InsertVerifyByFinance(VerifyByFinance objVerifyByFinance);
void InsertBulkVerifyByFinance(IEnumerable<VerifyByFinance> objVerifyByFinance);
void UpdateVerifyByFinance(VerifyByFinance objVerifyByFinance);
void DeleteVerifyByFinance(VerifyByFinance objVerifyByFinance);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
