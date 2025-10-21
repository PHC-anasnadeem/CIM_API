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
public interface Ivw_GetCaseFilesAgainstFinalIDService : IDisposable
{
 IEnumerable<vw_GetCaseFilesAgainstFinalID> Getvw_GetCaseFilesAgainstFinalIDs();
IQueryable<vw_GetCaseFilesAgainstFinalID> Getvw_GetCaseFilesAgainstFinalIDs(Expression<Func<vw_GetCaseFilesAgainstFinalID, bool>> where);
vw_GetCaseFilesAgainstFinalID Getvw_GetCaseFilesAgainstFinalIDById(int id);
void Insertvw_GetCaseFilesAgainstFinalID(vw_GetCaseFilesAgainstFinalID objvw_GetCaseFilesAgainstFinalID);
void InsertBulkvw_GetCaseFilesAgainstFinalID(IEnumerable<vw_GetCaseFilesAgainstFinalID> objvw_GetCaseFilesAgainstFinalID);
void Updatevw_GetCaseFilesAgainstFinalID(vw_GetCaseFilesAgainstFinalID objvw_GetCaseFilesAgainstFinalID);
void Deletevw_GetCaseFilesAgainstFinalID(vw_GetCaseFilesAgainstFinalID objvw_GetCaseFilesAgainstFinalID);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
