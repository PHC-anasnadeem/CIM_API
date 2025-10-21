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
public interface Ivw_GetAllModule_File_DetailService : IDisposable
{
 IEnumerable<vw_GetAllModule_File_Detail> Getvw_GetAllModule_File_Details();
IQueryable<vw_GetAllModule_File_Detail> Getvw_GetAllModule_File_Details(Expression<Func<vw_GetAllModule_File_Detail, bool>> where);
vw_GetAllModule_File_Detail Getvw_GetAllModule_File_DetailById(int id);
void Insertvw_GetAllModule_File_Detail(vw_GetAllModule_File_Detail objvw_GetAllModule_File_Detail);
void InsertBulkvw_GetAllModule_File_Detail(IEnumerable<vw_GetAllModule_File_Detail> objvw_GetAllModule_File_Detail);
void Updatevw_GetAllModule_File_Detail(vw_GetAllModule_File_Detail objvw_GetAllModule_File_Detail);
void Deletevw_GetAllModule_File_Detail(vw_GetAllModule_File_Detail objvw_GetAllModule_File_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
