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
public interface IRegional_OfficeService : IDisposable
{
 IEnumerable<Regional_Office> GetRegional_Offices();
IQueryable<Regional_Office> GetRegional_Offices(Expression<Func<Regional_Office, bool>> where);
Regional_Office GetRegional_OfficeById(int id);
void InsertRegional_Office(Regional_Office objRegional_Office);
void InsertBulkRegional_Office(IEnumerable<Regional_Office> objRegional_Office);
void UpdateRegional_Office(Regional_Office objRegional_Office);
void DeleteRegional_Office(Regional_Office objRegional_Office);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
