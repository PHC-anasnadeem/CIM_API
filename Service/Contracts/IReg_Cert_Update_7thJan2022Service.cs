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
public interface IReg_Cert_Update_7thJan2022Service : IDisposable
{
 IEnumerable<Reg_Cert_Update_7thJan2022> GetReg_Cert_Update_7thJan2022s();
IQueryable<Reg_Cert_Update_7thJan2022> GetReg_Cert_Update_7thJan2022s(Expression<Func<Reg_Cert_Update_7thJan2022, bool>> where);
Reg_Cert_Update_7thJan2022 GetReg_Cert_Update_7thJan2022ById(int id);
void InsertReg_Cert_Update_7thJan2022(Reg_Cert_Update_7thJan2022 objReg_Cert_Update_7thJan2022);
void InsertBulkReg_Cert_Update_7thJan2022(IEnumerable<Reg_Cert_Update_7thJan2022> objReg_Cert_Update_7thJan2022);
void UpdateReg_Cert_Update_7thJan2022(Reg_Cert_Update_7thJan2022 objReg_Cert_Update_7thJan2022);
void DeleteReg_Cert_Update_7thJan2022(Reg_Cert_Update_7thJan2022 objReg_Cert_Update_7thJan2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
