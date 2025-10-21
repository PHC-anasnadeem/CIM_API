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
public interface ItblImportDistrictGovtDataService : IDisposable
{
 IEnumerable<tblImportDistrictGovtData> GettblImportDistrictGovtDatas();
IQueryable<tblImportDistrictGovtData> GettblImportDistrictGovtDatas(Expression<Func<tblImportDistrictGovtData, bool>> where);
tblImportDistrictGovtData GettblImportDistrictGovtDataById(int id);
void InserttblImportDistrictGovtData(tblImportDistrictGovtData objtblImportDistrictGovtData);
void InsertBulktblImportDistrictGovtData(IEnumerable<tblImportDistrictGovtData> objtblImportDistrictGovtData);
void UpdatetblImportDistrictGovtData(tblImportDistrictGovtData objtblImportDistrictGovtData);
void DeletetblImportDistrictGovtData(tblImportDistrictGovtData objtblImportDistrictGovtData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
