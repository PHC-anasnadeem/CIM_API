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
public interface Ivw_GetAllFieldWorksDataService : IDisposable
{
 IEnumerable<vw_GetAllFieldWorksData> Getvw_GetAllFieldWorksDatas();
IQueryable<vw_GetAllFieldWorksData> Getvw_GetAllFieldWorksDatas(Expression<Func<vw_GetAllFieldWorksData, bool>> where);
vw_GetAllFieldWorksData Getvw_GetAllFieldWorksDataById(int id);
void Insertvw_GetAllFieldWorksData(vw_GetAllFieldWorksData objvw_GetAllFieldWorksData);
void InsertBulkvw_GetAllFieldWorksData(IEnumerable<vw_GetAllFieldWorksData> objvw_GetAllFieldWorksData);
void Updatevw_GetAllFieldWorksData(vw_GetAllFieldWorksData objvw_GetAllFieldWorksData);
void Deletevw_GetAllFieldWorksData(vw_GetAllFieldWorksData objvw_GetAllFieldWorksData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
