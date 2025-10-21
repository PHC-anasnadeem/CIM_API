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
public interface ItblAQCGeneralFeedBack_HistoryService : IDisposable
{
 IEnumerable<tblAQCGeneralFeedBack_History> GettblAQCGeneralFeedBack_Historys();
IQueryable<tblAQCGeneralFeedBack_History> GettblAQCGeneralFeedBack_Historys(Expression<Func<tblAQCGeneralFeedBack_History, bool>> where);
tblAQCGeneralFeedBack_History GettblAQCGeneralFeedBack_HistoryById(int id);
void InserttblAQCGeneralFeedBack_History(tblAQCGeneralFeedBack_History objtblAQCGeneralFeedBack_History);
void InsertBulktblAQCGeneralFeedBack_History(IEnumerable<tblAQCGeneralFeedBack_History> objtblAQCGeneralFeedBack_History);
void UpdatetblAQCGeneralFeedBack_History(tblAQCGeneralFeedBack_History objtblAQCGeneralFeedBack_History);
void DeletetblAQCGeneralFeedBack_History(tblAQCGeneralFeedBack_History objtblAQCGeneralFeedBack_History);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
