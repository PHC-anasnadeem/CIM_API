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
public interface Ivw_Caseworker_NameService : IDisposable
{
 IEnumerable<vw_Caseworker_Name> Getvw_Caseworker_Names();
IQueryable<vw_Caseworker_Name> Getvw_Caseworker_Names(Expression<Func<vw_Caseworker_Name, bool>> where);
vw_Caseworker_Name Getvw_Caseworker_NameById(int id);
void Insertvw_Caseworker_Name(vw_Caseworker_Name objvw_Caseworker_Name);
void InsertBulkvw_Caseworker_Name(IEnumerable<vw_Caseworker_Name> objvw_Caseworker_Name);
void Updatevw_Caseworker_Name(vw_Caseworker_Name objvw_Caseworker_Name);
void Deletevw_Caseworker_Name(vw_Caseworker_Name objvw_Caseworker_Name);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
