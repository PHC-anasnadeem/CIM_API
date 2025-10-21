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
public interface ItblDistrict_PunjabService : IDisposable
{
 IEnumerable<tblDistrict_Punjab> GettblDistrict_Punjabs();
IQueryable<tblDistrict_Punjab> GettblDistrict_Punjabs(Expression<Func<tblDistrict_Punjab, bool>> where);
tblDistrict_Punjab GettblDistrict_PunjabById(int id);
void InserttblDistrict_Punjab(tblDistrict_Punjab objtblDistrict_Punjab);
void InsertBulktblDistrict_Punjab(IEnumerable<tblDistrict_Punjab> objtblDistrict_Punjab);
void UpdatetblDistrict_Punjab(tblDistrict_Punjab objtblDistrict_Punjab);
void DeletetblDistrict_Punjab(tblDistrict_Punjab objtblDistrict_Punjab);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
