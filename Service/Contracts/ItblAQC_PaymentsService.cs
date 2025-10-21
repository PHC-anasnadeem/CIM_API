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
public interface ItblAQC_PaymentsService : IDisposable
{
 IEnumerable<tblAQC_Payments> GettblAQC_Paymentss();
IQueryable<tblAQC_Payments> GettblAQC_Paymentss(Expression<Func<tblAQC_Payments, bool>> where);
tblAQC_Payments GettblAQC_PaymentsById(int id);
void InserttblAQC_Payments(tblAQC_Payments objtblAQC_Payments);
void InsertBulktblAQC_Payments(IEnumerable<tblAQC_Payments> objtblAQC_Payments);
void UpdatetblAQC_Payments(tblAQC_Payments objtblAQC_Payments);
void DeletetblAQC_Payments(tblAQC_Payments objtblAQC_Payments);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
