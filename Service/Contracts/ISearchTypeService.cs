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
public interface ISearchTypeService : IDisposable
{
 IEnumerable<SearchType> GetSearchTypes();
IQueryable<SearchType> GetSearchTypes(Expression<Func<SearchType, bool>> where);
SearchType GetSearchTypeById(int id);
void InsertSearchType(SearchType objSearchType);
void InsertBulkSearchType(IEnumerable<SearchType> objSearchType);
void UpdateSearchType(SearchType objSearchType);
void DeleteSearchType(SearchType objSearchType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
