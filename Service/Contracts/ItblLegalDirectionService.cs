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
public interface ItblLegalDirectionService : IDisposable
{
 IEnumerable<tblLegalDirection> GettblLegalDirections();
IQueryable<tblLegalDirection> GettblLegalDirections(Expression<Func<tblLegalDirection, bool>> where);
tblLegalDirection GettblLegalDirectionById(int id);
void InserttblLegalDirection(tblLegalDirection objtblLegalDirection);
void InsertBulktblLegalDirection(IEnumerable<tblLegalDirection> objtblLegalDirection);
void UpdatetblLegalDirection(tblLegalDirection objtblLegalDirection);
void DeletetblLegalDirection(tblLegalDirection objtblLegalDirection);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
