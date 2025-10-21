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
public interface Ivw_GetAQCGeneralFeedBackService : IDisposable
{
 IEnumerable<vw_GetAQCGeneralFeedBack> Getvw_GetAQCGeneralFeedBacks();
IQueryable<vw_GetAQCGeneralFeedBack> Getvw_GetAQCGeneralFeedBacks(Expression<Func<vw_GetAQCGeneralFeedBack, bool>> where);
vw_GetAQCGeneralFeedBack Getvw_GetAQCGeneralFeedBackById(int id);
void Insertvw_GetAQCGeneralFeedBack(vw_GetAQCGeneralFeedBack objvw_GetAQCGeneralFeedBack);
void InsertBulkvw_GetAQCGeneralFeedBack(IEnumerable<vw_GetAQCGeneralFeedBack> objvw_GetAQCGeneralFeedBack);
void Updatevw_GetAQCGeneralFeedBack(vw_GetAQCGeneralFeedBack objvw_GetAQCGeneralFeedBack);
void Deletevw_GetAQCGeneralFeedBack(vw_GetAQCGeneralFeedBack objvw_GetAQCGeneralFeedBack);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
