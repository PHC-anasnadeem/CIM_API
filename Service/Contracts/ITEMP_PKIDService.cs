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
public interface ITEMP_PKIDService : IDisposable
{
 IEnumerable<TEMP_PKID> GetTEMP_PKIDs();
IQueryable<TEMP_PKID> GetTEMP_PKIDs(Expression<Func<TEMP_PKID, bool>> where);
TEMP_PKID GetTEMP_PKIDById(int id);
void InsertTEMP_PKID(TEMP_PKID objTEMP_PKID);
void InsertBulkTEMP_PKID(IEnumerable<TEMP_PKID> objTEMP_PKID);
void UpdateTEMP_PKID(TEMP_PKID objTEMP_PKID);
void DeleteTEMP_PKID(TEMP_PKID objTEMP_PKID);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
