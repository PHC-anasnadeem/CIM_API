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
public interface ItblMobileTeam_BKP_18FEB2022Service : IDisposable
{
 IEnumerable<tblMobileTeam_BKP_18FEB2022> GettblMobileTeam_BKP_18FEB2022s();
IQueryable<tblMobileTeam_BKP_18FEB2022> GettblMobileTeam_BKP_18FEB2022s(Expression<Func<tblMobileTeam_BKP_18FEB2022, bool>> where);
tblMobileTeam_BKP_18FEB2022 GettblMobileTeam_BKP_18FEB2022ById(int id);
void InserttblMobileTeam_BKP_18FEB2022(tblMobileTeam_BKP_18FEB2022 objtblMobileTeam_BKP_18FEB2022);
void InsertBulktblMobileTeam_BKP_18FEB2022(IEnumerable<tblMobileTeam_BKP_18FEB2022> objtblMobileTeam_BKP_18FEB2022);
void UpdatetblMobileTeam_BKP_18FEB2022(tblMobileTeam_BKP_18FEB2022 objtblMobileTeam_BKP_18FEB2022);
void DeletetblMobileTeam_BKP_18FEB2022(tblMobileTeam_BKP_18FEB2022 objtblMobileTeam_BKP_18FEB2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
