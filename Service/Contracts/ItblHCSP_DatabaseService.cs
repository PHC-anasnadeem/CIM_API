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
public interface ItblHCSP_DatabaseService : IDisposable
{
 IEnumerable<tblHCSP_Database> GettblHCSP_Databases();
IQueryable<tblHCSP_Database> GettblHCSP_Databases(Expression<Func<tblHCSP_Database, bool>> where);
tblHCSP_Database GettblHCSP_DatabaseById(int id);
void InserttblHCSP_Database(tblHCSP_Database objtblHCSP_Database);
void InsertBulktblHCSP_Database(IEnumerable<tblHCSP_Database> objtblHCSP_Database);
void UpdatetblHCSP_Database(tblHCSP_Database objtblHCSP_Database);
void DeletetblHCSP_Database(tblHCSP_Database objtblHCSP_Database);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
