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
public interface ItblHcsp_TrainingDetailService : IDisposable
{
 IEnumerable<tblHcsp_TrainingDetail> GettblHcsp_TrainingDetails();
IQueryable<tblHcsp_TrainingDetail> GettblHcsp_TrainingDetails(Expression<Func<tblHcsp_TrainingDetail, bool>> where);
tblHcsp_TrainingDetail GettblHcsp_TrainingDetailById(int id);
void InserttblHcsp_TrainingDetail(tblHcsp_TrainingDetail objtblHcsp_TrainingDetail);
void InsertBulktblHcsp_TrainingDetail(IEnumerable<tblHcsp_TrainingDetail> objtblHcsp_TrainingDetail);
void UpdatetblHcsp_TrainingDetail(tblHcsp_TrainingDetail objtblHcsp_TrainingDetail);
void DeletetblHcsp_TrainingDetail(tblHcsp_TrainingDetail objtblHcsp_TrainingDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
