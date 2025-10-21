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
public interface ItblHCETypeService : IDisposable
{
 IEnumerable<tblHCEType> GettblHCETypes();
IQueryable<tblHCEType> GettblHCETypes(Expression<Func<tblHCEType, bool>> where);
tblHCEType GettblHCETypeById(int id);
void InserttblHCEType(tblHCEType objtblHCEType);
void InsertBulktblHCEType(IEnumerable<tblHCEType> objtblHCEType);
void UpdatetblHCEType(tblHCEType objtblHCEType);
void DeletetblHCEType(tblHCEType objtblHCEType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
