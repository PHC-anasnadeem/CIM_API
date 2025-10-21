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
public interface Ivw_GetAllComplaints_OtherCaseService : IDisposable
{
 IEnumerable<vw_GetAllComplaints_OtherCase> Getvw_GetAllComplaints_OtherCases();
IQueryable<vw_GetAllComplaints_OtherCase> Getvw_GetAllComplaints_OtherCases(Expression<Func<vw_GetAllComplaints_OtherCase, bool>> where);
vw_GetAllComplaints_OtherCase Getvw_GetAllComplaints_OtherCaseById(int id);
void Insertvw_GetAllComplaints_OtherCase(vw_GetAllComplaints_OtherCase objvw_GetAllComplaints_OtherCase);
void InsertBulkvw_GetAllComplaints_OtherCase(IEnumerable<vw_GetAllComplaints_OtherCase> objvw_GetAllComplaints_OtherCase);
void Updatevw_GetAllComplaints_OtherCase(vw_GetAllComplaints_OtherCase objvw_GetAllComplaints_OtherCase);
void Deletevw_GetAllComplaints_OtherCase(vw_GetAllComplaints_OtherCase objvw_GetAllComplaints_OtherCase);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
