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
public interface ItblLegalDisposalNatureService : IDisposable
{
 IEnumerable<tblLegalDisposalNature> GettblLegalDisposalNatures();
IQueryable<tblLegalDisposalNature> GettblLegalDisposalNatures(Expression<Func<tblLegalDisposalNature, bool>> where);
tblLegalDisposalNature GettblLegalDisposalNatureById(int id);
void InserttblLegalDisposalNature(tblLegalDisposalNature objtblLegalDisposalNature);
void InsertBulktblLegalDisposalNature(IEnumerable<tblLegalDisposalNature> objtblLegalDisposalNature);
void UpdatetblLegalDisposalNature(tblLegalDisposalNature objtblLegalDisposalNature);
void DeletetblLegalDisposalNature(tblLegalDisposalNature objtblLegalDisposalNature);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
