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
public interface ItblLegal_PaymentsService : IDisposable
{
 IEnumerable<tblLegal_Payments> GettblLegal_Paymentss();
IQueryable<tblLegal_Payments> GettblLegal_Paymentss(Expression<Func<tblLegal_Payments, bool>> where);
tblLegal_Payments GettblLegal_PaymentsById(int id);
void InserttblLegal_Payments(tblLegal_Payments objtblLegal_Payments);
void InsertBulktblLegal_Payments(IEnumerable<tblLegal_Payments> objtblLegal_Payments);
void UpdatetblLegal_Payments(tblLegal_Payments objtblLegal_Payments);
void DeletetblLegal_Payments(tblLegal_Payments objtblLegal_Payments);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
