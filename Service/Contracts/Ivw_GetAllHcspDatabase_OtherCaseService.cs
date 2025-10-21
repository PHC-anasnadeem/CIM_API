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
public interface Ivw_GetAllHcspDatabase_OtherCaseService : IDisposable
{
 IEnumerable<vw_GetAllHcspDatabase_OtherCase> Getvw_GetAllHcspDatabase_OtherCases();
IQueryable<vw_GetAllHcspDatabase_OtherCase> Getvw_GetAllHcspDatabase_OtherCases(Expression<Func<vw_GetAllHcspDatabase_OtherCase, bool>> where);
vw_GetAllHcspDatabase_OtherCase Getvw_GetAllHcspDatabase_OtherCaseById(int id);
void Insertvw_GetAllHcspDatabase_OtherCase(vw_GetAllHcspDatabase_OtherCase objvw_GetAllHcspDatabase_OtherCase);
void InsertBulkvw_GetAllHcspDatabase_OtherCase(IEnumerable<vw_GetAllHcspDatabase_OtherCase> objvw_GetAllHcspDatabase_OtherCase);
void Updatevw_GetAllHcspDatabase_OtherCase(vw_GetAllHcspDatabase_OtherCase objvw_GetAllHcspDatabase_OtherCase);
void Deletevw_GetAllHcspDatabase_OtherCase(vw_GetAllHcspDatabase_OtherCase objvw_GetAllHcspDatabase_OtherCase);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
