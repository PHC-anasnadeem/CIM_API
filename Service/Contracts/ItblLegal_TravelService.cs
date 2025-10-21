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
public interface ItblLegal_TravelService : IDisposable
{
 IEnumerable<tblLegal_Travel> GettblLegal_Travels();
IQueryable<tblLegal_Travel> GettblLegal_Travels(Expression<Func<tblLegal_Travel, bool>> where);
tblLegal_Travel GettblLegal_TravelById(int id);
void InserttblLegal_Travel(tblLegal_Travel objtblLegal_Travel);
void InsertBulktblLegal_Travel(IEnumerable<tblLegal_Travel> objtblLegal_Travel);
void UpdatetblLegal_Travel(tblLegal_Travel objtblLegal_Travel);
void DeletetblLegal_Travel(tblLegal_Travel objtblLegal_Travel);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
