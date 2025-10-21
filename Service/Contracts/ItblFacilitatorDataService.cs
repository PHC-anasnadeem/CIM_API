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
public interface ItblFacilitatorDataService : IDisposable
{
 IEnumerable<tblFacilitatorData> GettblFacilitatorDatas();
IQueryable<tblFacilitatorData> GettblFacilitatorDatas(Expression<Func<tblFacilitatorData, bool>> where);
tblFacilitatorData GettblFacilitatorDataById(int id);
void InserttblFacilitatorData(tblFacilitatorData objtblFacilitatorData);
void InsertBulktblFacilitatorData(IEnumerable<tblFacilitatorData> objtblFacilitatorData);
void UpdatetblFacilitatorData(tblFacilitatorData objtblFacilitatorData);
void DeletetblFacilitatorData(tblFacilitatorData objtblFacilitatorData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
