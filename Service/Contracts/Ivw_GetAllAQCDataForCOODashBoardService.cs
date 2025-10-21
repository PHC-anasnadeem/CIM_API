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
public interface Ivw_GetAllAQCDataForCOODashBoardService : IDisposable
{
 IEnumerable<vw_GetAllAQCDataForCOODashBoard> Getvw_GetAllAQCDataForCOODashBoards();
IQueryable<vw_GetAllAQCDataForCOODashBoard> Getvw_GetAllAQCDataForCOODashBoards(Expression<Func<vw_GetAllAQCDataForCOODashBoard, bool>> where);
vw_GetAllAQCDataForCOODashBoard Getvw_GetAllAQCDataForCOODashBoardById(int id);
void Insertvw_GetAllAQCDataForCOODashBoard(vw_GetAllAQCDataForCOODashBoard objvw_GetAllAQCDataForCOODashBoard);
void InsertBulkvw_GetAllAQCDataForCOODashBoard(IEnumerable<vw_GetAllAQCDataForCOODashBoard> objvw_GetAllAQCDataForCOODashBoard);
void Updatevw_GetAllAQCDataForCOODashBoard(vw_GetAllAQCDataForCOODashBoard objvw_GetAllAQCDataForCOODashBoard);
void Deletevw_GetAllAQCDataForCOODashBoard(vw_GetAllAQCDataForCOODashBoard objvw_GetAllAQCDataForCOODashBoard);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
