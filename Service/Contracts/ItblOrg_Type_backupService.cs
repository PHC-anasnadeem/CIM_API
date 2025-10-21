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
public interface ItblOrg_Type_backupService : IDisposable
{
 IEnumerable<tblOrg_Type_backup> GettblOrg_Type_backups();
IQueryable<tblOrg_Type_backup> GettblOrg_Type_backups(Expression<Func<tblOrg_Type_backup, bool>> where);
tblOrg_Type_backup GettblOrg_Type_backupById(int id);
void InserttblOrg_Type_backup(tblOrg_Type_backup objtblOrg_Type_backup);
void InsertBulktblOrg_Type_backup(IEnumerable<tblOrg_Type_backup> objtblOrg_Type_backup);
void UpdatetblOrg_Type_backup(tblOrg_Type_backup objtblOrg_Type_backup);
void DeletetblOrg_Type_backup(tblOrg_Type_backup objtblOrg_Type_backup);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
