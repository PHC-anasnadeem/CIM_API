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
public interface ItblReceivedService : IDisposable
{
 IEnumerable<tblReceived> GettblReceiveds();
IQueryable<tblReceived> GettblReceiveds(Expression<Func<tblReceived, bool>> where);
tblReceived GettblReceivedById(int id);
void InserttblReceived(tblReceived objtblReceived);
void InsertBulktblReceived(IEnumerable<tblReceived> objtblReceived);
void UpdatetblReceived(tblReceived objtblReceived);
void DeletetblReceived(tblReceived objtblReceived);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
