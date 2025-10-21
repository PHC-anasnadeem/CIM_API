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
public interface ItblLegalDirectionAlert_TransService : IDisposable
{
 IEnumerable<tblLegalDirectionAlert_Trans> GettblLegalDirectionAlert_Transs();
IQueryable<tblLegalDirectionAlert_Trans> GettblLegalDirectionAlert_Transs(Expression<Func<tblLegalDirectionAlert_Trans, bool>> where);
tblLegalDirectionAlert_Trans GettblLegalDirectionAlert_TransById(int id);
void InserttblLegalDirectionAlert_Trans(tblLegalDirectionAlert_Trans objtblLegalDirectionAlert_Trans);
void InsertBulktblLegalDirectionAlert_Trans(IEnumerable<tblLegalDirectionAlert_Trans> objtblLegalDirectionAlert_Trans);
void UpdatetblLegalDirectionAlert_Trans(tblLegalDirectionAlert_Trans objtblLegalDirectionAlert_Trans);
void DeletetblLegalDirectionAlert_Trans(tblLegalDirectionAlert_Trans objtblLegalDirectionAlert_Trans);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
