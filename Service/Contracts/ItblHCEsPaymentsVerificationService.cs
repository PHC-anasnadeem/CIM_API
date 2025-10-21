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
public interface ItblHCEsPaymentsVerificationService : IDisposable
{
 IEnumerable<tblHCEsPaymentsVerification> GettblHCEsPaymentsVerifications();
IQueryable<tblHCEsPaymentsVerification> GettblHCEsPaymentsVerifications(Expression<Func<tblHCEsPaymentsVerification, bool>> where);
tblHCEsPaymentsVerification GettblHCEsPaymentsVerificationById(int id);
void InserttblHCEsPaymentsVerification(tblHCEsPaymentsVerification objtblHCEsPaymentsVerification);
void InsertBulktblHCEsPaymentsVerification(IEnumerable<tblHCEsPaymentsVerification> objtblHCEsPaymentsVerification);
void UpdatetblHCEsPaymentsVerification(tblHCEsPaymentsVerification objtblHCEsPaymentsVerification);
void DeletetblHCEsPaymentsVerification(tblHCEsPaymentsVerification objtblHCEsPaymentsVerification);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
