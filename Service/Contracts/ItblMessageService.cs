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
public interface ItblMessageService : IDisposable
{
 IEnumerable<tblMessage> GettblMessages();
IQueryable<tblMessage> GettblMessages(Expression<Func<tblMessage, bool>> where);
tblMessage GettblMessageById(int id);
void InserttblMessage(tblMessage objtblMessage);
void InsertBulktblMessage(IEnumerable<tblMessage> objtblMessage);
void UpdatetblMessage(tblMessage objtblMessage);
void DeletetblMessage(tblMessage objtblMessage);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
