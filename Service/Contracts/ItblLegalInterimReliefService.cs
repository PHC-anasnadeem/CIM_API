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
public interface ItblLegalInterimReliefService : IDisposable
{
 IEnumerable<tblLegalInterimRelief> GettblLegalInterimReliefs();
IQueryable<tblLegalInterimRelief> GettblLegalInterimReliefs(Expression<Func<tblLegalInterimRelief, bool>> where);
tblLegalInterimRelief GettblLegalInterimReliefById(int id);
void InserttblLegalInterimRelief(tblLegalInterimRelief objtblLegalInterimRelief);
void InsertBulktblLegalInterimRelief(IEnumerable<tblLegalInterimRelief> objtblLegalInterimRelief);
void UpdatetblLegalInterimRelief(tblLegalInterimRelief objtblLegalInterimRelief);
void DeletetblLegalInterimRelief(tblLegalInterimRelief objtblLegalInterimRelief);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
