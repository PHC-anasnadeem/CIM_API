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
public interface ItblConfigurationService : IDisposable
{
 IEnumerable<tblConfiguration> GettblConfigurations();
IQueryable<tblConfiguration> GettblConfigurations(Expression<Func<tblConfiguration, bool>> where);
tblConfiguration GettblConfigurationById(int id);
void InserttblConfiguration(tblConfiguration objtblConfiguration);
void InsertBulktblConfiguration(IEnumerable<tblConfiguration> objtblConfiguration);
void UpdatetblConfiguration(tblConfiguration objtblConfiguration);
void DeletetblConfiguration(tblConfiguration objtblConfiguration);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
