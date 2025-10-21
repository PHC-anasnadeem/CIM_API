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
public interface ILAP_HCE_TrainingService : IDisposable
{
 IEnumerable<LAP_HCE_Training> GetLAP_HCE_Trainings();
IQueryable<LAP_HCE_Training> GetLAP_HCE_Trainings(Expression<Func<LAP_HCE_Training, bool>> where);
LAP_HCE_Training GetLAP_HCE_TrainingById(int id);
void InsertLAP_HCE_Training(LAP_HCE_Training objLAP_HCE_Training);
void InsertBulkLAP_HCE_Training(IEnumerable<LAP_HCE_Training> objLAP_HCE_Training);
void UpdateLAP_HCE_Training(LAP_HCE_Training objLAP_HCE_Training);
void DeleteLAP_HCE_Training(LAP_HCE_Training objLAP_HCE_Training);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
