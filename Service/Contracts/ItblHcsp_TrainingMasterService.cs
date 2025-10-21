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
public interface ItblHcsp_TrainingMasterService : IDisposable
{
 IEnumerable<tblHcsp_TrainingMaster> GettblHcsp_TrainingMasters();
IQueryable<tblHcsp_TrainingMaster> GettblHcsp_TrainingMasters(Expression<Func<tblHcsp_TrainingMaster, bool>> where);
tblHcsp_TrainingMaster GettblHcsp_TrainingMasterById(int id);
void InserttblHcsp_TrainingMaster(tblHcsp_TrainingMaster objtblHcsp_TrainingMaster);
void InsertBulktblHcsp_TrainingMaster(IEnumerable<tblHcsp_TrainingMaster> objtblHcsp_TrainingMaster);
void UpdatetblHcsp_TrainingMaster(tblHcsp_TrainingMaster objtblHcsp_TrainingMaster);
void DeletetblHcsp_TrainingMaster(tblHcsp_TrainingMaster objtblHcsp_TrainingMaster);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
