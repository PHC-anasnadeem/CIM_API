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
public interface ITEMP_2024_222Service : IDisposable
{
 IEnumerable<TEMP_2024_222> GetTEMP_2024_222s();
IQueryable<TEMP_2024_222> GetTEMP_2024_222s(Expression<Func<TEMP_2024_222, bool>> where);
TEMP_2024_222 GetTEMP_2024_222ById(int id);
void InsertTEMP_2024_222(TEMP_2024_222 objTEMP_2024_222);
void InsertBulkTEMP_2024_222(IEnumerable<TEMP_2024_222> objTEMP_2024_222);
void UpdateTEMP_2024_222(TEMP_2024_222 objTEMP_2024_222);
void DeleteTEMP_2024_222(TEMP_2024_222 objTEMP_2024_222);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
