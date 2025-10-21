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
public interface Ivw_complaints_basic_infoService : IDisposable
{
 IEnumerable<vw_complaints_basic_info> Getvw_complaints_basic_infos();
IQueryable<vw_complaints_basic_info> Getvw_complaints_basic_infos(Expression<Func<vw_complaints_basic_info, bool>> where);
vw_complaints_basic_info Getvw_complaints_basic_infoById(int id);
void Insertvw_complaints_basic_info(vw_complaints_basic_info objvw_complaints_basic_info);
void InsertBulkvw_complaints_basic_info(IEnumerable<vw_complaints_basic_info> objvw_complaints_basic_info);
void Updatevw_complaints_basic_info(vw_complaints_basic_info objvw_complaints_basic_info);
void Deletevw_complaints_basic_info(vw_complaints_basic_info objvw_complaints_basic_info);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
