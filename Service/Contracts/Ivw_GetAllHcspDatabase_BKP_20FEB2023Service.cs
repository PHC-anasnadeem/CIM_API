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
public interface Ivw_GetAllHcspDatabase_BKP_20FEB2023Service : IDisposable
{
 IEnumerable<vw_GetAllHcspDatabase_BKP_20FEB2023> Getvw_GetAllHcspDatabase_BKP_20FEB2023s();
IQueryable<vw_GetAllHcspDatabase_BKP_20FEB2023> Getvw_GetAllHcspDatabase_BKP_20FEB2023s(Expression<Func<vw_GetAllHcspDatabase_BKP_20FEB2023, bool>> where);
vw_GetAllHcspDatabase_BKP_20FEB2023 Getvw_GetAllHcspDatabase_BKP_20FEB2023ById(int id);
void Insertvw_GetAllHcspDatabase_BKP_20FEB2023(vw_GetAllHcspDatabase_BKP_20FEB2023 objvw_GetAllHcspDatabase_BKP_20FEB2023);
void InsertBulkvw_GetAllHcspDatabase_BKP_20FEB2023(IEnumerable<vw_GetAllHcspDatabase_BKP_20FEB2023> objvw_GetAllHcspDatabase_BKP_20FEB2023);
void Updatevw_GetAllHcspDatabase_BKP_20FEB2023(vw_GetAllHcspDatabase_BKP_20FEB2023 objvw_GetAllHcspDatabase_BKP_20FEB2023);
void Deletevw_GetAllHcspDatabase_BKP_20FEB2023(vw_GetAllHcspDatabase_BKP_20FEB2023 objvw_GetAllHcspDatabase_BKP_20FEB2023);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
