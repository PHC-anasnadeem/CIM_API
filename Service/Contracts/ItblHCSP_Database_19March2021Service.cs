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
public interface ItblHCSP_Database_19March2021Service : IDisposable
{
 IEnumerable<tblHCSP_Database_19March2021> GettblHCSP_Database_19March2021s();
IQueryable<tblHCSP_Database_19March2021> GettblHCSP_Database_19March2021s(Expression<Func<tblHCSP_Database_19March2021, bool>> where);
tblHCSP_Database_19March2021 GettblHCSP_Database_19March2021ById(int id);
void InserttblHCSP_Database_19March2021(tblHCSP_Database_19March2021 objtblHCSP_Database_19March2021);
void InsertBulktblHCSP_Database_19March2021(IEnumerable<tblHCSP_Database_19March2021> objtblHCSP_Database_19March2021);
void UpdatetblHCSP_Database_19March2021(tblHCSP_Database_19March2021 objtblHCSP_Database_19March2021);
void DeletetblHCSP_Database_19March2021(tblHCSP_Database_19March2021 objtblHCSP_Database_19March2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
