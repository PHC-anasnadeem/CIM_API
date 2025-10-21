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
public interface ItblAQCGeneralFeedBackService : IDisposable
{
 IEnumerable<tblAQCGeneralFeedBack> GettblAQCGeneralFeedBacks();
IQueryable<tblAQCGeneralFeedBack> GettblAQCGeneralFeedBacks(Expression<Func<tblAQCGeneralFeedBack, bool>> where);
tblAQCGeneralFeedBack GettblAQCGeneralFeedBackById(int id);
void InserttblAQCGeneralFeedBack(tblAQCGeneralFeedBack objtblAQCGeneralFeedBack);
void InsertBulktblAQCGeneralFeedBack(IEnumerable<tblAQCGeneralFeedBack> objtblAQCGeneralFeedBack);
void UpdatetblAQCGeneralFeedBack(tblAQCGeneralFeedBack objtblAQCGeneralFeedBack);
void DeletetblAQCGeneralFeedBack(tblAQCGeneralFeedBack objtblAQCGeneralFeedBack);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
