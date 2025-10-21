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
public interface ItblTrainingMaster_backupService : IDisposable
{
 IEnumerable<tblTrainingMaster_backup> GettblTrainingMaster_backups();
IQueryable<tblTrainingMaster_backup> GettblTrainingMaster_backups(Expression<Func<tblTrainingMaster_backup, bool>> where);
tblTrainingMaster_backup GettblTrainingMaster_backupById(int id);
void InserttblTrainingMaster_backup(tblTrainingMaster_backup objtblTrainingMaster_backup);
void InsertBulktblTrainingMaster_backup(IEnumerable<tblTrainingMaster_backup> objtblTrainingMaster_backup);
void UpdatetblTrainingMaster_backup(tblTrainingMaster_backup objtblTrainingMaster_backup);
void DeletetblTrainingMaster_backup(tblTrainingMaster_backup objtblTrainingMaster_backup);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
