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
public interface ItblPublic_PrivateService : IDisposable
{
 IEnumerable<tblPublic_Private> GettblPublic_Privates();
IQueryable<tblPublic_Private> GettblPublic_Privates(Expression<Func<tblPublic_Private, bool>> where);
tblPublic_Private GettblPublic_PrivateById(int id);
void InserttblPublic_Private(tblPublic_Private objtblPublic_Private);
void InsertBulktblPublic_Private(IEnumerable<tblPublic_Private> objtblPublic_Private);
void UpdatetblPublic_Private(tblPublic_Private objtblPublic_Private);
void DeletetblPublic_Private(tblPublic_Private objtblPublic_Private);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
