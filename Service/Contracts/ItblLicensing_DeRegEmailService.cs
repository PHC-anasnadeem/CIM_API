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
public interface ItblLicensing_DeRegEmailService : IDisposable
{
 IEnumerable<tblLicensing_DeRegEmail> GettblLicensing_DeRegEmails();
IQueryable<tblLicensing_DeRegEmail> GettblLicensing_DeRegEmails(Expression<Func<tblLicensing_DeRegEmail, bool>> where);
tblLicensing_DeRegEmail GettblLicensing_DeRegEmailById(int id);
void InserttblLicensing_DeRegEmail(tblLicensing_DeRegEmail objtblLicensing_DeRegEmail);
void InsertBulktblLicensing_DeRegEmail(IEnumerable<tblLicensing_DeRegEmail> objtblLicensing_DeRegEmail);
void UpdatetblLicensing_DeRegEmail(tblLicensing_DeRegEmail objtblLicensing_DeRegEmail);
void DeletetblLicensing_DeRegEmail(tblLicensing_DeRegEmail objtblLicensing_DeRegEmail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
