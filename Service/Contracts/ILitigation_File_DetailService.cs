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
public interface ILitigation_File_DetailService : IDisposable
{
 IEnumerable<Litigation_File_Detail> GetLitigation_File_Details();
IQueryable<Litigation_File_Detail> GetLitigation_File_Details(Expression<Func<Litigation_File_Detail, bool>> where);
Litigation_File_Detail GetLitigation_File_DetailById(int id);
void InsertLitigation_File_Detail(Litigation_File_Detail objLitigation_File_Detail);
void InsertBulkLitigation_File_Detail(IEnumerable<Litigation_File_Detail> objLitigation_File_Detail);
void UpdateLitigation_File_Detail(Litigation_File_Detail objLitigation_File_Detail);
void DeleteLitigation_File_Detail(Litigation_File_Detail objLitigation_File_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
