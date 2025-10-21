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
public interface Ivw_GetAllHcspDatabaseService : IDisposable
{
 IEnumerable<vw_GetAllHcspDatabase> Getvw_GetAllHcspDatabases();
IQueryable<vw_GetAllHcspDatabase> Getvw_GetAllHcspDatabases(Expression<Func<vw_GetAllHcspDatabase, bool>> where);
vw_GetAllHcspDatabase Getvw_GetAllHcspDatabaseById(int id);
void Insertvw_GetAllHcspDatabase(vw_GetAllHcspDatabase objvw_GetAllHcspDatabase);
void InsertBulkvw_GetAllHcspDatabase(IEnumerable<vw_GetAllHcspDatabase> objvw_GetAllHcspDatabase);
void Updatevw_GetAllHcspDatabase(vw_GetAllHcspDatabase objvw_GetAllHcspDatabase);
void Deletevw_GetAllHcspDatabase(vw_GetAllHcspDatabase objvw_GetAllHcspDatabase);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
