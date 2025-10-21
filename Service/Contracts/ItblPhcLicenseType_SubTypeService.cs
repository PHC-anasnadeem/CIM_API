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
public interface ItblPhcLicenseType_SubTypeService : IDisposable
{
 IEnumerable<tblPhcLicenseType_SubType> GettblPhcLicenseType_SubTypes();
IQueryable<tblPhcLicenseType_SubType> GettblPhcLicenseType_SubTypes(Expression<Func<tblPhcLicenseType_SubType, bool>> where);
tblPhcLicenseType_SubType GettblPhcLicenseType_SubTypeById(int id);
void InserttblPhcLicenseType_SubType(tblPhcLicenseType_SubType objtblPhcLicenseType_SubType);
void InsertBulktblPhcLicenseType_SubType(IEnumerable<tblPhcLicenseType_SubType> objtblPhcLicenseType_SubType);
void UpdatetblPhcLicenseType_SubType(tblPhcLicenseType_SubType objtblPhcLicenseType_SubType);
void DeletetblPhcLicenseType_SubType(tblPhcLicenseType_SubType objtblPhcLicenseType_SubType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
