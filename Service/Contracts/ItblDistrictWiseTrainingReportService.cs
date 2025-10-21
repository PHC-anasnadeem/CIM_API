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
public interface ItblDistrictWiseTrainingReportService : IDisposable
{
 IEnumerable<tblDistrictWiseTrainingReport> GettblDistrictWiseTrainingReports();
IQueryable<tblDistrictWiseTrainingReport> GettblDistrictWiseTrainingReports(Expression<Func<tblDistrictWiseTrainingReport, bool>> where);
tblDistrictWiseTrainingReport GettblDistrictWiseTrainingReportById(int id);
void InserttblDistrictWiseTrainingReport(tblDistrictWiseTrainingReport objtblDistrictWiseTrainingReport);
void InsertBulktblDistrictWiseTrainingReport(IEnumerable<tblDistrictWiseTrainingReport> objtblDistrictWiseTrainingReport);
void UpdatetblDistrictWiseTrainingReport(tblDistrictWiseTrainingReport objtblDistrictWiseTrainingReport);
void DeletetblDistrictWiseTrainingReport(tblDistrictWiseTrainingReport objtblDistrictWiseTrainingReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
