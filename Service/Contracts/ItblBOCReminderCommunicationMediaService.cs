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
public interface ItblBOCReminderCommunicationMediaService : IDisposable
{
 IEnumerable<tblBOCReminderCommunicationMedia> GettblBOCReminderCommunicationMedias();
IQueryable<tblBOCReminderCommunicationMedia> GettblBOCReminderCommunicationMedias(Expression<Func<tblBOCReminderCommunicationMedia, bool>> where);
tblBOCReminderCommunicationMedia GettblBOCReminderCommunicationMediaById(int id);
void InserttblBOCReminderCommunicationMedia(tblBOCReminderCommunicationMedia objtblBOCReminderCommunicationMedia);
void InsertBulktblBOCReminderCommunicationMedia(IEnumerable<tblBOCReminderCommunicationMedia> objtblBOCReminderCommunicationMedia);
void UpdatetblBOCReminderCommunicationMedia(tblBOCReminderCommunicationMedia objtblBOCReminderCommunicationMedia);
void DeletetblBOCReminderCommunicationMedia(tblBOCReminderCommunicationMedia objtblBOCReminderCommunicationMedia);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
