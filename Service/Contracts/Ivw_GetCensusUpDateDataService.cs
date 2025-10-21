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
public interface Ivw_GetCensusUpDateDataService : IDisposable
{
 IEnumerable<vw_GetCensusUpDateData> Getvw_GetCensusUpDateDatas();
IQueryable<vw_GetCensusUpDateData> Getvw_GetCensusUpDateDatas(Expression<Func<vw_GetCensusUpDateData, bool>> where);
vw_GetCensusUpDateData Getvw_GetCensusUpDateDataById(int id);
void Insertvw_GetCensusUpDateData(vw_GetCensusUpDateData objvw_GetCensusUpDateData);
void InsertBulkvw_GetCensusUpDateData(IEnumerable<vw_GetCensusUpDateData> objvw_GetCensusUpDateData);
void Updatevw_GetCensusUpDateData(vw_GetCensusUpDateData objvw_GetCensusUpDateData);
void Deletevw_GetCensusUpDateData(vw_GetCensusUpDateData objvw_GetCensusUpDateData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
