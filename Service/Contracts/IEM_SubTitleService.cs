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
public interface IEM_SubTitleService : IDisposable
{
 IEnumerable<EM_SubTitle> GetEM_SubTitles();
IQueryable<EM_SubTitle> GetEM_SubTitles(Expression<Func<EM_SubTitle, bool>> where);
EM_SubTitle GetEM_SubTitleById(int id);
void InsertEM_SubTitle(EM_SubTitle objEM_SubTitle);
void InsertBulkEM_SubTitle(IEnumerable<EM_SubTitle> objEM_SubTitle);
void UpdateEM_SubTitle(EM_SubTitle objEM_SubTitle);
void DeleteEM_SubTitle(EM_SubTitle objEM_SubTitle);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
