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
public interface ItblStatus_LicensingService : IDisposable
{
 IEnumerable<tblStatus_Licensing> GettblStatus_Licensings();
IQueryable<tblStatus_Licensing> GettblStatus_Licensings(Expression<Func<tblStatus_Licensing, bool>> where);
tblStatus_Licensing GettblStatus_LicensingById(int id);
void InserttblStatus_Licensing(tblStatus_Licensing objtblStatus_Licensing);
void InsertBulktblStatus_Licensing(IEnumerable<tblStatus_Licensing> objtblStatus_Licensing);
void UpdatetblStatus_Licensing(tblStatus_Licensing objtblStatus_Licensing);
void DeletetblStatus_Licensing(tblStatus_Licensing objtblStatus_Licensing);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
