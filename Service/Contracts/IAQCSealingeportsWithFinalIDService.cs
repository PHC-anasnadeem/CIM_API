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
public interface IAQCSealingeportsWithFinalIDService : IDisposable
{
 IEnumerable<AQCSealingeportsWithFinalID> GetAQCSealingeportsWithFinalIDs();
IQueryable<AQCSealingeportsWithFinalID> GetAQCSealingeportsWithFinalIDs(Expression<Func<AQCSealingeportsWithFinalID, bool>> where);
AQCSealingeportsWithFinalID GetAQCSealingeportsWithFinalIDById(int id);
void InsertAQCSealingeportsWithFinalID(AQCSealingeportsWithFinalID objAQCSealingeportsWithFinalID);
void InsertBulkAQCSealingeportsWithFinalID(IEnumerable<AQCSealingeportsWithFinalID> objAQCSealingeportsWithFinalID);
void UpdateAQCSealingeportsWithFinalID(AQCSealingeportsWithFinalID objAQCSealingeportsWithFinalID);
void DeleteAQCSealingeportsWithFinalID(AQCSealingeportsWithFinalID objAQCSealingeportsWithFinalID);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
