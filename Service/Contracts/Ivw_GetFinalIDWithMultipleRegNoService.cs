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
public interface Ivw_GetFinalIDWithMultipleRegNoService : IDisposable
{
 IEnumerable<vw_GetFinalIDWithMultipleRegNo> Getvw_GetFinalIDWithMultipleRegNos();
IQueryable<vw_GetFinalIDWithMultipleRegNo> Getvw_GetFinalIDWithMultipleRegNos(Expression<Func<vw_GetFinalIDWithMultipleRegNo, bool>> where);
vw_GetFinalIDWithMultipleRegNo Getvw_GetFinalIDWithMultipleRegNoById(int id);
void Insertvw_GetFinalIDWithMultipleRegNo(vw_GetFinalIDWithMultipleRegNo objvw_GetFinalIDWithMultipleRegNo);
void InsertBulkvw_GetFinalIDWithMultipleRegNo(IEnumerable<vw_GetFinalIDWithMultipleRegNo> objvw_GetFinalIDWithMultipleRegNo);
void Updatevw_GetFinalIDWithMultipleRegNo(vw_GetFinalIDWithMultipleRegNo objvw_GetFinalIDWithMultipleRegNo);
void Deletevw_GetFinalIDWithMultipleRegNo(vw_GetFinalIDWithMultipleRegNo objvw_GetFinalIDWithMultipleRegNo);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
