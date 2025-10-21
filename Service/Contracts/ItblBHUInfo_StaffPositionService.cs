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
public interface ItblBHUInfo_StaffPositionService : IDisposable
{
 IEnumerable<tblBHUInfo_StaffPosition> GettblBHUInfo_StaffPositions();
IQueryable<tblBHUInfo_StaffPosition> GettblBHUInfo_StaffPositions(Expression<Func<tblBHUInfo_StaffPosition, bool>> where);
tblBHUInfo_StaffPosition GettblBHUInfo_StaffPositionById(int id);
void InserttblBHUInfo_StaffPosition(tblBHUInfo_StaffPosition objtblBHUInfo_StaffPosition);
void InsertBulktblBHUInfo_StaffPosition(IEnumerable<tblBHUInfo_StaffPosition> objtblBHUInfo_StaffPosition);
void UpdatetblBHUInfo_StaffPosition(tblBHUInfo_StaffPosition objtblBHUInfo_StaffPosition);
void DeletetblBHUInfo_StaffPosition(tblBHUInfo_StaffPosition objtblBHUInfo_StaffPosition);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
