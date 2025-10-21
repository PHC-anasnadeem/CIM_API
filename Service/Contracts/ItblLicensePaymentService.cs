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
public interface ItblLicensePaymentService : IDisposable
{
 IEnumerable<tblLicensePayment> GettblLicensePayments();
IQueryable<tblLicensePayment> GettblLicensePayments(Expression<Func<tblLicensePayment, bool>> where);
tblLicensePayment GettblLicensePaymentById(int id);
void InserttblLicensePayment(tblLicensePayment objtblLicensePayment);
void InsertBulktblLicensePayment(IEnumerable<tblLicensePayment> objtblLicensePayment);
void UpdatetblLicensePayment(tblLicensePayment objtblLicensePayment);
void DeletetblLicensePayment(tblLicensePayment objtblLicensePayment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
