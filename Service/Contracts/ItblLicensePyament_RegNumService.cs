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
public interface ItblLicensePyament_RegNumService : IDisposable
{
 IEnumerable<tblLicensePyament_RegNum> GettblLicensePyament_RegNums();
IQueryable<tblLicensePyament_RegNum> GettblLicensePyament_RegNums(Expression<Func<tblLicensePyament_RegNum, bool>> where);
tblLicensePyament_RegNum GettblLicensePyament_RegNumById(int id);
void InserttblLicensePyament_RegNum(tblLicensePyament_RegNum objtblLicensePyament_RegNum);
void InsertBulktblLicensePyament_RegNum(IEnumerable<tblLicensePyament_RegNum> objtblLicensePyament_RegNum);
void UpdatetblLicensePyament_RegNum(tblLicensePyament_RegNum objtblLicensePyament_RegNum);
void DeletetblLicensePyament_RegNum(tblLicensePyament_RegNum objtblLicensePyament_RegNum);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
