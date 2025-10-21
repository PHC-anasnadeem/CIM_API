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
public interface ItblComplaint_PaymentsService : IDisposable
{
 IEnumerable<tblComplaint_Payments> GettblComplaint_Paymentss();
IQueryable<tblComplaint_Payments> GettblComplaint_Paymentss(Expression<Func<tblComplaint_Payments, bool>> where);
tblComplaint_Payments GettblComplaint_PaymentsById(int id);
void InserttblComplaint_Payments(tblComplaint_Payments objtblComplaint_Payments);
void InsertBulktblComplaint_Payments(IEnumerable<tblComplaint_Payments> objtblComplaint_Payments);
void UpdatetblComplaint_Payments(tblComplaint_Payments objtblComplaint_Payments);
void DeletetblComplaint_Payments(tblComplaint_Payments objtblComplaint_Payments);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
