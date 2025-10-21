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
public interface Ivw_GetPatientComplaintForLAPService : IDisposable
{
 IEnumerable<vw_GetPatientComplaintForLAP> Getvw_GetPatientComplaintForLAPs();
IQueryable<vw_GetPatientComplaintForLAP> Getvw_GetPatientComplaintForLAPs(Expression<Func<vw_GetPatientComplaintForLAP, bool>> where);
vw_GetPatientComplaintForLAP Getvw_GetPatientComplaintForLAPById(int id);
void Insertvw_GetPatientComplaintForLAP(vw_GetPatientComplaintForLAP objvw_GetPatientComplaintForLAP);
void InsertBulkvw_GetPatientComplaintForLAP(IEnumerable<vw_GetPatientComplaintForLAP> objvw_GetPatientComplaintForLAP);
void Updatevw_GetPatientComplaintForLAP(vw_GetPatientComplaintForLAP objvw_GetPatientComplaintForLAP);
void Deletevw_GetPatientComplaintForLAP(vw_GetPatientComplaintForLAP objvw_GetPatientComplaintForLAP);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
