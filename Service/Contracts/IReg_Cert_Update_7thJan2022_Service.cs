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
public interface IReg_Cert_Update_7thJan2022_Service : IDisposable
{
 IEnumerable<Reg_Cert_Update_7thJan2022_> GetReg_Cert_Update_7thJan2022_s();
IQueryable<Reg_Cert_Update_7thJan2022_> GetReg_Cert_Update_7thJan2022_s(Expression<Func<Reg_Cert_Update_7thJan2022_, bool>> where);
Reg_Cert_Update_7thJan2022_ GetReg_Cert_Update_7thJan2022_ById(int id);
void InsertReg_Cert_Update_7thJan2022_(Reg_Cert_Update_7thJan2022_ objReg_Cert_Update_7thJan2022_);
void InsertBulkReg_Cert_Update_7thJan2022_(IEnumerable<Reg_Cert_Update_7thJan2022_> objReg_Cert_Update_7thJan2022_);
void UpdateReg_Cert_Update_7thJan2022_(Reg_Cert_Update_7thJan2022_ objReg_Cert_Update_7thJan2022_);
void DeleteReg_Cert_Update_7thJan2022_(Reg_Cert_Update_7thJan2022_ objReg_Cert_Update_7thJan2022_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
