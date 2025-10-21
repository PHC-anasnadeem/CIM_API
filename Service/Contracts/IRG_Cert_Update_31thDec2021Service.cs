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
public interface IRG_Cert_Update_31thDec2021Service : IDisposable
{
 IEnumerable<RG_Cert_Update_31thDec2021> GetRG_Cert_Update_31thDec2021s();
IQueryable<RG_Cert_Update_31thDec2021> GetRG_Cert_Update_31thDec2021s(Expression<Func<RG_Cert_Update_31thDec2021, bool>> where);
RG_Cert_Update_31thDec2021 GetRG_Cert_Update_31thDec2021ById(int id);
void InsertRG_Cert_Update_31thDec2021(RG_Cert_Update_31thDec2021 objRG_Cert_Update_31thDec2021);
void InsertBulkRG_Cert_Update_31thDec2021(IEnumerable<RG_Cert_Update_31thDec2021> objRG_Cert_Update_31thDec2021);
void UpdateRG_Cert_Update_31thDec2021(RG_Cert_Update_31thDec2021 objRG_Cert_Update_31thDec2021);
void DeleteRG_Cert_Update_31thDec2021(RG_Cert_Update_31thDec2021 objRG_Cert_Update_31thDec2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
