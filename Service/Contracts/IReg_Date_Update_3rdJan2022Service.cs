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
public interface IReg_Date_Update_3rdJan2022Service : IDisposable
{
 IEnumerable<Reg_Date_Update_3rdJan2022> GetReg_Date_Update_3rdJan2022s();
IQueryable<Reg_Date_Update_3rdJan2022> GetReg_Date_Update_3rdJan2022s(Expression<Func<Reg_Date_Update_3rdJan2022, bool>> where);
Reg_Date_Update_3rdJan2022 GetReg_Date_Update_3rdJan2022ById(int id);
void InsertReg_Date_Update_3rdJan2022(Reg_Date_Update_3rdJan2022 objReg_Date_Update_3rdJan2022);
void InsertBulkReg_Date_Update_3rdJan2022(IEnumerable<Reg_Date_Update_3rdJan2022> objReg_Date_Update_3rdJan2022);
void UpdateReg_Date_Update_3rdJan2022(Reg_Date_Update_3rdJan2022 objReg_Date_Update_3rdJan2022);
void DeleteReg_Date_Update_3rdJan2022(Reg_Date_Update_3rdJan2022 objReg_Date_Update_3rdJan2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
