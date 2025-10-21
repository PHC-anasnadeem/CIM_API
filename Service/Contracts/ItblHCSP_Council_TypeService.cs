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
public interface ItblHCSP_Council_TypeService : IDisposable
{
 IEnumerable<tblHCSP_Council_Type> GettblHCSP_Council_Types();
IQueryable<tblHCSP_Council_Type> GettblHCSP_Council_Types(Expression<Func<tblHCSP_Council_Type, bool>> where);
tblHCSP_Council_Type GettblHCSP_Council_TypeById(int id);
void InserttblHCSP_Council_Type(tblHCSP_Council_Type objtblHCSP_Council_Type);
void InsertBulktblHCSP_Council_Type(IEnumerable<tblHCSP_Council_Type> objtblHCSP_Council_Type);
void UpdatetblHCSP_Council_Type(tblHCSP_Council_Type objtblHCSP_Council_Type);
void DeletetblHCSP_Council_Type(tblHCSP_Council_Type objtblHCSP_Council_Type);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
