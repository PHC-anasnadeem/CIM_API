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
public interface ItblMobileTeam_BKP_27NOV023Service : IDisposable
{
 IEnumerable<tblMobileTeam_BKP_27NOV023> GettblMobileTeam_BKP_27NOV023s();
IQueryable<tblMobileTeam_BKP_27NOV023> GettblMobileTeam_BKP_27NOV023s(Expression<Func<tblMobileTeam_BKP_27NOV023, bool>> where);
tblMobileTeam_BKP_27NOV023 GettblMobileTeam_BKP_27NOV023ById(int id);
void InserttblMobileTeam_BKP_27NOV023(tblMobileTeam_BKP_27NOV023 objtblMobileTeam_BKP_27NOV023);
void InsertBulktblMobileTeam_BKP_27NOV023(IEnumerable<tblMobileTeam_BKP_27NOV023> objtblMobileTeam_BKP_27NOV023);
void UpdatetblMobileTeam_BKP_27NOV023(tblMobileTeam_BKP_27NOV023 objtblMobileTeam_BKP_27NOV023);
void DeletetblMobileTeam_BKP_27NOV023(tblMobileTeam_BKP_27NOV023 objtblMobileTeam_BKP_27NOV023);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
