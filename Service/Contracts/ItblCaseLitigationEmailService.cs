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
public interface ItblCaseLitigationEmailService : IDisposable
{
 IEnumerable<tblCaseLitigationEmail> GettblCaseLitigationEmails();
IQueryable<tblCaseLitigationEmail> GettblCaseLitigationEmails(Expression<Func<tblCaseLitigationEmail, bool>> where);
tblCaseLitigationEmail GettblCaseLitigationEmailById(int id);
void InserttblCaseLitigationEmail(tblCaseLitigationEmail objtblCaseLitigationEmail);
void InsertBulktblCaseLitigationEmail(IEnumerable<tblCaseLitigationEmail> objtblCaseLitigationEmail);
void UpdatetblCaseLitigationEmail(tblCaseLitigationEmail objtblCaseLitigationEmail);
void DeletetblCaseLitigationEmail(tblCaseLitigationEmail objtblCaseLitigationEmail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
