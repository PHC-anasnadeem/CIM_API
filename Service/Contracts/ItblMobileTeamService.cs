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
public interface ItblMobileTeamService : IDisposable
{
 IEnumerable<tblMobileTeam> GettblMobileTeams();
IQueryable<tblMobileTeam> GettblMobileTeams(Expression<Func<tblMobileTeam, bool>> where);
tblMobileTeam GettblMobileTeamById(int id);
void InserttblMobileTeam(tblMobileTeam objtblMobileTeam);
void InsertBulktblMobileTeam(IEnumerable<tblMobileTeam> objtblMobileTeam);
void UpdatetblMobileTeam(tblMobileTeam objtblMobileTeam);
void DeletetblMobileTeam(tblMobileTeam objtblMobileTeam);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
