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
public interface IEM_TitleService : IDisposable
{
 IEnumerable<EM_Title> GetEM_Titles();
IQueryable<EM_Title> GetEM_Titles(Expression<Func<EM_Title, bool>> where);
EM_Title GetEM_TitleById(int id);
void InsertEM_Title(EM_Title objEM_Title);
void InsertBulkEM_Title(IEnumerable<EM_Title> objEM_Title);
void UpdateEM_Title(EM_Title objEM_Title);
void DeleteEM_Title(EM_Title objEM_Title);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
