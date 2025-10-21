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
public interface ItblFederalCouncilService : IDisposable
{
 IEnumerable<tblFederalCouncil> GettblFederalCouncils();
IQueryable<tblFederalCouncil> GettblFederalCouncils(Expression<Func<tblFederalCouncil, bool>> where);
tblFederalCouncil GettblFederalCouncilById(int id);
void InserttblFederalCouncil(tblFederalCouncil objtblFederalCouncil);
void InsertBulktblFederalCouncil(IEnumerable<tblFederalCouncil> objtblFederalCouncil);
void UpdatetblFederalCouncil(tblFederalCouncil objtblFederalCouncil);
void DeletetblFederalCouncil(tblFederalCouncil objtblFederalCouncil);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
