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
public interface ItblFacilitatorService : IDisposable
{
 IEnumerable<tblFacilitator> GettblFacilitators();
IQueryable<tblFacilitator> GettblFacilitators(Expression<Func<tblFacilitator, bool>> where);
tblFacilitator GettblFacilitatorById(int id);
void InserttblFacilitator(tblFacilitator objtblFacilitator);
void InsertBulktblFacilitator(IEnumerable<tblFacilitator> objtblFacilitator);
void UpdatetblFacilitator(tblFacilitator objtblFacilitator);
void DeletetblFacilitator(tblFacilitator objtblFacilitator);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
