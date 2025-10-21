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
public interface ItblTHQ_DHQInformationService : IDisposable
{
 IEnumerable<tblTHQ_DHQInformation> GettblTHQ_DHQInformations();
IQueryable<tblTHQ_DHQInformation> GettblTHQ_DHQInformations(Expression<Func<tblTHQ_DHQInformation, bool>> where);
tblTHQ_DHQInformation GettblTHQ_DHQInformationById(int id);
void InserttblTHQ_DHQInformation(tblTHQ_DHQInformation objtblTHQ_DHQInformation);
void InsertBulktblTHQ_DHQInformation(IEnumerable<tblTHQ_DHQInformation> objtblTHQ_DHQInformation);
void UpdatetblTHQ_DHQInformation(tblTHQ_DHQInformation objtblTHQ_DHQInformation);
void DeletetblTHQ_DHQInformation(tblTHQ_DHQInformation objtblTHQ_DHQInformation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
