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
public interface ItblBOCDecisionReminderService : IDisposable
{
 IEnumerable<tblBOCDecisionReminder> GettblBOCDecisionReminders();
IQueryable<tblBOCDecisionReminder> GettblBOCDecisionReminders(Expression<Func<tblBOCDecisionReminder, bool>> where);
tblBOCDecisionReminder GettblBOCDecisionReminderById(int id);
void InserttblBOCDecisionReminder(tblBOCDecisionReminder objtblBOCDecisionReminder);
void InsertBulktblBOCDecisionReminder(IEnumerable<tblBOCDecisionReminder> objtblBOCDecisionReminder);
void UpdatetblBOCDecisionReminder(tblBOCDecisionReminder objtblBOCDecisionReminder);
void DeletetblBOCDecisionReminder(tblBOCDecisionReminder objtblBOCDecisionReminder);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
