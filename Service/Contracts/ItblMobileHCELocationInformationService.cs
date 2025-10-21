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
public interface ItblMobileHCELocationInformationService : IDisposable
{
 IEnumerable<tblMobileHCELocationInformation> GettblMobileHCELocationInformations();
IQueryable<tblMobileHCELocationInformation> GettblMobileHCELocationInformations(Expression<Func<tblMobileHCELocationInformation, bool>> where);
tblMobileHCELocationInformation GettblMobileHCELocationInformationById(int id);
void InserttblMobileHCELocationInformation(tblMobileHCELocationInformation objtblMobileHCELocationInformation);
void InsertBulktblMobileHCELocationInformation(IEnumerable<tblMobileHCELocationInformation> objtblMobileHCELocationInformation);
void UpdatetblMobileHCELocationInformation(tblMobileHCELocationInformation objtblMobileHCELocationInformation);
void DeletetblMobileHCELocationInformation(tblMobileHCELocationInformation objtblMobileHCELocationInformation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
