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
public interface ItblQuackActionTypeService : IDisposable
{
 IEnumerable<tblQuackActionType> GettblQuackActionTypes();
IQueryable<tblQuackActionType> GettblQuackActionTypes(Expression<Func<tblQuackActionType, bool>> where);
tblQuackActionType GettblQuackActionTypeById(int id);
void InserttblQuackActionType(tblQuackActionType objtblQuackActionType);
void InsertBulktblQuackActionType(IEnumerable<tblQuackActionType> objtblQuackActionType);
void UpdatetblQuackActionType(tblQuackActionType objtblQuackActionType);
void DeletetblQuackActionType(tblQuackActionType objtblQuackActionType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
