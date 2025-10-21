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
public interface Itbl_HCETraining_tempService : IDisposable
{
 IEnumerable<tbl_HCETraining_temp> Gettbl_HCETraining_temps();
IQueryable<tbl_HCETraining_temp> Gettbl_HCETraining_temps(Expression<Func<tbl_HCETraining_temp, bool>> where);
tbl_HCETraining_temp Gettbl_HCETraining_tempById(int id);
void Inserttbl_HCETraining_temp(tbl_HCETraining_temp objtbl_HCETraining_temp);
void InsertBulktbl_HCETraining_temp(IEnumerable<tbl_HCETraining_temp> objtbl_HCETraining_temp);
void Updatetbl_HCETraining_temp(tbl_HCETraining_temp objtbl_HCETraining_temp);
void Deletetbl_HCETraining_temp(tbl_HCETraining_temp objtbl_HCETraining_temp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
