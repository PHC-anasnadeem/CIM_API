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
public interface ItblMobileTeam_BKP_14Jun2022Service : IDisposable
{
 IEnumerable<tblMobileTeam_BKP_14Jun2022> GettblMobileTeam_BKP_14Jun2022s();
IQueryable<tblMobileTeam_BKP_14Jun2022> GettblMobileTeam_BKP_14Jun2022s(Expression<Func<tblMobileTeam_BKP_14Jun2022, bool>> where);
tblMobileTeam_BKP_14Jun2022 GettblMobileTeam_BKP_14Jun2022ById(int id);
void InserttblMobileTeam_BKP_14Jun2022(tblMobileTeam_BKP_14Jun2022 objtblMobileTeam_BKP_14Jun2022);
void InsertBulktblMobileTeam_BKP_14Jun2022(IEnumerable<tblMobileTeam_BKP_14Jun2022> objtblMobileTeam_BKP_14Jun2022);
void UpdatetblMobileTeam_BKP_14Jun2022(tblMobileTeam_BKP_14Jun2022 objtblMobileTeam_BKP_14Jun2022);
void DeletetblMobileTeam_BKP_14Jun2022(tblMobileTeam_BKP_14Jun2022 objtblMobileTeam_BKP_14Jun2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
