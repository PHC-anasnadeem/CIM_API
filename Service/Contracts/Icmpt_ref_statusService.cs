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
public interface Icmpt_ref_statusService : IDisposable
{
 IEnumerable<cmpt_ref_status> Getcmpt_ref_statuss();
IQueryable<cmpt_ref_status> Getcmpt_ref_statuss(Expression<Func<cmpt_ref_status, bool>> where);
cmpt_ref_status Getcmpt_ref_statusById(int id);
void Insertcmpt_ref_status(cmpt_ref_status objcmpt_ref_status);
void InsertBulkcmpt_ref_status(IEnumerable<cmpt_ref_status> objcmpt_ref_status);
void Updatecmpt_ref_status(cmpt_ref_status objcmpt_ref_status);
void Deletecmpt_ref_status(cmpt_ref_status objcmpt_ref_status);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
