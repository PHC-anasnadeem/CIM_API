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
public interface ItblLegalCaseDisposalMethodService : IDisposable
{
 IEnumerable<tblLegalCaseDisposalMethod> GettblLegalCaseDisposalMethods();
IQueryable<tblLegalCaseDisposalMethod> GettblLegalCaseDisposalMethods(Expression<Func<tblLegalCaseDisposalMethod, bool>> where);
tblLegalCaseDisposalMethod GettblLegalCaseDisposalMethodById(int id);
void InserttblLegalCaseDisposalMethod(tblLegalCaseDisposalMethod objtblLegalCaseDisposalMethod);
void InsertBulktblLegalCaseDisposalMethod(IEnumerable<tblLegalCaseDisposalMethod> objtblLegalCaseDisposalMethod);
void UpdatetblLegalCaseDisposalMethod(tblLegalCaseDisposalMethod objtblLegalCaseDisposalMethod);
void DeletetblLegalCaseDisposalMethod(tblLegalCaseDisposalMethod objtblLegalCaseDisposalMethod);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
