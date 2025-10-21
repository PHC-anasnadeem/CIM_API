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
public interface ItblCollection_TypeService : IDisposable
{
 IEnumerable<tblCollection_Type> GettblCollection_Types();
IQueryable<tblCollection_Type> GettblCollection_Types(Expression<Func<tblCollection_Type, bool>> where);
tblCollection_Type GettblCollection_TypeById(int id);
void InserttblCollection_Type(tblCollection_Type objtblCollection_Type);
void InsertBulktblCollection_Type(IEnumerable<tblCollection_Type> objtblCollection_Type);
void UpdatetblCollection_Type(tblCollection_Type objtblCollection_Type);
void DeletetblCollection_Type(tblCollection_Type objtblCollection_Type);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
