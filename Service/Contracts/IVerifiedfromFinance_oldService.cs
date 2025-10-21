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
public interface IVerifiedfromFinance_oldService : IDisposable
{
 IEnumerable<VerifiedfromFinance_old> GetVerifiedfromFinance_olds();
IQueryable<VerifiedfromFinance_old> GetVerifiedfromFinance_olds(Expression<Func<VerifiedfromFinance_old, bool>> where);
VerifiedfromFinance_old GetVerifiedfromFinance_oldById(int id);
void InsertVerifiedfromFinance_old(VerifiedfromFinance_old objVerifiedfromFinance_old);
void InsertBulkVerifiedfromFinance_old(IEnumerable<VerifiedfromFinance_old> objVerifiedfromFinance_old);
void UpdateVerifiedfromFinance_old(VerifiedfromFinance_old objVerifiedfromFinance_old);
void DeleteVerifiedfromFinance_old(VerifiedfromFinance_old objVerifiedfromFinance_old);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
