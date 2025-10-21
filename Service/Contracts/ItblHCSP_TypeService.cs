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
public interface ItblHCSP_TypeService : IDisposable
{
 IEnumerable<tblHCSP_Type> GettblHCSP_Types();
IQueryable<tblHCSP_Type> GettblHCSP_Types(Expression<Func<tblHCSP_Type, bool>> where);
tblHCSP_Type GettblHCSP_TypeById(int id);
void InserttblHCSP_Type(tblHCSP_Type objtblHCSP_Type);
void InsertBulktblHCSP_Type(IEnumerable<tblHCSP_Type> objtblHCSP_Type);
void UpdatetblHCSP_Type(tblHCSP_Type objtblHCSP_Type);
void DeletetblHCSP_Type(tblHCSP_Type objtblHCSP_Type);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
