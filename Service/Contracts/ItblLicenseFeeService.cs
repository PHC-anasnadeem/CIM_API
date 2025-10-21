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
public interface ItblLicenseFeeService : IDisposable
{
 IEnumerable<tblLicenseFee> GettblLicenseFees();
IQueryable<tblLicenseFee> GettblLicenseFees(Expression<Func<tblLicenseFee, bool>> where);
tblLicenseFee GettblLicenseFeeById(int id);
void InserttblLicenseFee(tblLicenseFee objtblLicenseFee);
void InsertBulktblLicenseFee(IEnumerable<tblLicenseFee> objtblLicenseFee);
void UpdatetblLicenseFee(tblLicenseFee objtblLicenseFee);
void DeletetblLicenseFee(tblLicenseFee objtblLicenseFee);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
