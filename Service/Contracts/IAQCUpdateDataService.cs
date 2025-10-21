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
public interface IAQCUpdateDataService : IDisposable
{
 IEnumerable<AQCUpdateData> GetAQCUpdateDatas();
IQueryable<AQCUpdateData> GetAQCUpdateDatas(Expression<Func<AQCUpdateData, bool>> where);
AQCUpdateData GetAQCUpdateDataById(int id);
void InsertAQCUpdateData(AQCUpdateData objAQCUpdateData);
void InsertBulkAQCUpdateData(IEnumerable<AQCUpdateData> objAQCUpdateData);
void UpdateAQCUpdateData(AQCUpdateData objAQCUpdateData);
void DeleteAQCUpdateData(AQCUpdateData objAQCUpdateData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
