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
public interface ILIST1Load_Service : IDisposable
{
 IEnumerable<LIST1Load_> GetLIST1Load_s();
IQueryable<LIST1Load_> GetLIST1Load_s(Expression<Func<LIST1Load_, bool>> where);
LIST1Load_ GetLIST1Load_ById(int id);
void InsertLIST1Load_(LIST1Load_ objLIST1Load_);
void InsertBulkLIST1Load_(IEnumerable<LIST1Load_> objLIST1Load_);
void UpdateLIST1Load_(LIST1Load_ objLIST1Load_);
void DeleteLIST1Load_(LIST1Load_ objLIST1Load_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
