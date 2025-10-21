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
public interface Ivw_GetAllCaseLitigationService : IDisposable
{
 IEnumerable<vw_GetAllCaseLitigation> Getvw_GetAllCaseLitigations();
IQueryable<vw_GetAllCaseLitigation> Getvw_GetAllCaseLitigations(Expression<Func<vw_GetAllCaseLitigation, bool>> where);
vw_GetAllCaseLitigation Getvw_GetAllCaseLitigationById(int id);
void Insertvw_GetAllCaseLitigation(vw_GetAllCaseLitigation objvw_GetAllCaseLitigation);
void InsertBulkvw_GetAllCaseLitigation(IEnumerable<vw_GetAllCaseLitigation> objvw_GetAllCaseLitigation);
void Updatevw_GetAllCaseLitigation(vw_GetAllCaseLitigation objvw_GetAllCaseLitigation);
void Deletevw_GetAllCaseLitigation(vw_GetAllCaseLitigation objvw_GetAllCaseLitigation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
