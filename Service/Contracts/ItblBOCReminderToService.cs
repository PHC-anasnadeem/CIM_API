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
public interface ItblBOCReminderToService : IDisposable
{
 IEnumerable<tblBOCReminderTo> GettblBOCReminderTos();
IQueryable<tblBOCReminderTo> GettblBOCReminderTos(Expression<Func<tblBOCReminderTo, bool>> where);
tblBOCReminderTo GettblBOCReminderToById(int id);
void InserttblBOCReminderTo(tblBOCReminderTo objtblBOCReminderTo);
void InsertBulktblBOCReminderTo(IEnumerable<tblBOCReminderTo> objtblBOCReminderTo);
void UpdatetblBOCReminderTo(tblBOCReminderTo objtblBOCReminderTo);
void DeletetblBOCReminderTo(tblBOCReminderTo objtblBOCReminderTo);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
