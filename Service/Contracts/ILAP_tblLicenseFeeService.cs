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
public interface ILAP_tblLicenseFeeService : IDisposable
{
 IEnumerable<LAP_tblLicenseFee> GetLAP_tblLicenseFees();
IQueryable<LAP_tblLicenseFee> GetLAP_tblLicenseFees(Expression<Func<LAP_tblLicenseFee, bool>> where);
LAP_tblLicenseFee GetLAP_tblLicenseFeeById(int id);
void InsertLAP_tblLicenseFee(LAP_tblLicenseFee objLAP_tblLicenseFee);
void InsertBulkLAP_tblLicenseFee(IEnumerable<LAP_tblLicenseFee> objLAP_tblLicenseFee);
void UpdateLAP_tblLicenseFee(LAP_tblLicenseFee objLAP_tblLicenseFee);
void DeleteLAP_tblLicenseFee(LAP_tblLicenseFee objLAP_tblLicenseFee);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
