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
public interface IPL_Cert_Update_31thDec2021Service : IDisposable
{
 IEnumerable<PL_Cert_Update_31thDec2021> GetPL_Cert_Update_31thDec2021s();
IQueryable<PL_Cert_Update_31thDec2021> GetPL_Cert_Update_31thDec2021s(Expression<Func<PL_Cert_Update_31thDec2021, bool>> where);
PL_Cert_Update_31thDec2021 GetPL_Cert_Update_31thDec2021ById(int id);
void InsertPL_Cert_Update_31thDec2021(PL_Cert_Update_31thDec2021 objPL_Cert_Update_31thDec2021);
void InsertBulkPL_Cert_Update_31thDec2021(IEnumerable<PL_Cert_Update_31thDec2021> objPL_Cert_Update_31thDec2021);
void UpdatePL_Cert_Update_31thDec2021(PL_Cert_Update_31thDec2021 objPL_Cert_Update_31thDec2021);
void DeletePL_Cert_Update_31thDec2021(PL_Cert_Update_31thDec2021 objPL_Cert_Update_31thDec2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
