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
public interface ItblMobileHCEBasicInformationUpdateService : IDisposable
{
 IEnumerable<tblMobileHCEBasicInformationUpdate> GettblMobileHCEBasicInformationUpdates();
IQueryable<tblMobileHCEBasicInformationUpdate> GettblMobileHCEBasicInformationUpdates(Expression<Func<tblMobileHCEBasicInformationUpdate, bool>> where);
tblMobileHCEBasicInformationUpdate GettblMobileHCEBasicInformationUpdateById(int id);
void InserttblMobileHCEBasicInformationUpdate(tblMobileHCEBasicInformationUpdate objtblMobileHCEBasicInformationUpdate);
void InsertBulktblMobileHCEBasicInformationUpdate(IEnumerable<tblMobileHCEBasicInformationUpdate> objtblMobileHCEBasicInformationUpdate);
void UpdatetblMobileHCEBasicInformationUpdate(tblMobileHCEBasicInformationUpdate objtblMobileHCEBasicInformationUpdate);
void DeletetblMobileHCEBasicInformationUpdate(tblMobileHCEBasicInformationUpdate objtblMobileHCEBasicInformationUpdate);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
