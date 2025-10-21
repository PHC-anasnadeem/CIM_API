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
public interface ItblHCE_LicenseFeeService : IDisposable
{
 IEnumerable<tblHCE_LicenseFee> GettblHCE_LicenseFees();
IQueryable<tblHCE_LicenseFee> GettblHCE_LicenseFees(Expression<Func<tblHCE_LicenseFee, bool>> where);
tblHCE_LicenseFee GettblHCE_LicenseFeeById(int id);
void InserttblHCE_LicenseFee(tblHCE_LicenseFee objtblHCE_LicenseFee);
void InsertBulktblHCE_LicenseFee(IEnumerable<tblHCE_LicenseFee> objtblHCE_LicenseFee);
void UpdatetblHCE_LicenseFee(tblHCE_LicenseFee objtblHCE_LicenseFee);
void DeletetblHCE_LicenseFee(tblHCE_LicenseFee objtblHCE_LicenseFee);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
