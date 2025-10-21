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
public interface IReg_Date_Update_7thJan2022__Service : IDisposable
{
 IEnumerable<Reg_Date_Update_7thJan2022__> GetReg_Date_Update_7thJan2022__s();
IQueryable<Reg_Date_Update_7thJan2022__> GetReg_Date_Update_7thJan2022__s(Expression<Func<Reg_Date_Update_7thJan2022__, bool>> where);
Reg_Date_Update_7thJan2022__ GetReg_Date_Update_7thJan2022__ById(int id);
void InsertReg_Date_Update_7thJan2022__(Reg_Date_Update_7thJan2022__ objReg_Date_Update_7thJan2022__);
void InsertBulkReg_Date_Update_7thJan2022__(IEnumerable<Reg_Date_Update_7thJan2022__> objReg_Date_Update_7thJan2022__);
void UpdateReg_Date_Update_7thJan2022__(Reg_Date_Update_7thJan2022__ objReg_Date_Update_7thJan2022__);
void DeleteReg_Date_Update_7thJan2022__(Reg_Date_Update_7thJan2022__ objReg_Date_Update_7thJan2022__);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
