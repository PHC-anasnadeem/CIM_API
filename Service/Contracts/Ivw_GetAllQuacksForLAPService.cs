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
public interface Ivw_GetAllQuacksForLAPService : IDisposable
{
 IEnumerable<vw_GetAllQuacksForLAP> Getvw_GetAllQuacksForLAPs();
IQueryable<vw_GetAllQuacksForLAP> Getvw_GetAllQuacksForLAPs(Expression<Func<vw_GetAllQuacksForLAP, bool>> where);
vw_GetAllQuacksForLAP Getvw_GetAllQuacksForLAPById(int id);
void Insertvw_GetAllQuacksForLAP(vw_GetAllQuacksForLAP objvw_GetAllQuacksForLAP);
void InsertBulkvw_GetAllQuacksForLAP(IEnumerable<vw_GetAllQuacksForLAP> objvw_GetAllQuacksForLAP);
void Updatevw_GetAllQuacksForLAP(vw_GetAllQuacksForLAP objvw_GetAllQuacksForLAP);
void Deletevw_GetAllQuacksForLAP(vw_GetAllQuacksForLAP objvw_GetAllQuacksForLAP);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
