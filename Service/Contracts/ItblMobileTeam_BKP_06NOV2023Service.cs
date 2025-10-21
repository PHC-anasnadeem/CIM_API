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
public interface ItblMobileTeam_BKP_06NOV2023Service : IDisposable
{
 IEnumerable<tblMobileTeam_BKP_06NOV2023> GettblMobileTeam_BKP_06NOV2023s();
IQueryable<tblMobileTeam_BKP_06NOV2023> GettblMobileTeam_BKP_06NOV2023s(Expression<Func<tblMobileTeam_BKP_06NOV2023, bool>> where);
tblMobileTeam_BKP_06NOV2023 GettblMobileTeam_BKP_06NOV2023ById(int id);
void InserttblMobileTeam_BKP_06NOV2023(tblMobileTeam_BKP_06NOV2023 objtblMobileTeam_BKP_06NOV2023);
void InsertBulktblMobileTeam_BKP_06NOV2023(IEnumerable<tblMobileTeam_BKP_06NOV2023> objtblMobileTeam_BKP_06NOV2023);
void UpdatetblMobileTeam_BKP_06NOV2023(tblMobileTeam_BKP_06NOV2023 objtblMobileTeam_BKP_06NOV2023);
void DeletetblMobileTeam_BKP_06NOV2023(tblMobileTeam_BKP_06NOV2023 objtblMobileTeam_BKP_06NOV2023);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
