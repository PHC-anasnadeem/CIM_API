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
public interface ILIST2Load_Service : IDisposable
{
 IEnumerable<LIST2Load_> GetLIST2Load_s();
IQueryable<LIST2Load_> GetLIST2Load_s(Expression<Func<LIST2Load_, bool>> where);
LIST2Load_ GetLIST2Load_ById(int id);
void InsertLIST2Load_(LIST2Load_ objLIST2Load_);
void InsertBulkLIST2Load_(IEnumerable<LIST2Load_> objLIST2Load_);
void UpdateLIST2Load_(LIST2Load_ objLIST2Load_);
void DeleteLIST2Load_(LIST2Load_ objLIST2Load_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
