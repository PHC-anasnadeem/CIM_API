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
public interface ItblReg_ServicesListService : IDisposable
{
 IEnumerable<tblReg_ServicesList> GettblReg_ServicesLists();
IQueryable<tblReg_ServicesList> GettblReg_ServicesLists(Expression<Func<tblReg_ServicesList, bool>> where);
tblReg_ServicesList GettblReg_ServicesListById(int id);
void InserttblReg_ServicesList(tblReg_ServicesList objtblReg_ServicesList);
void InsertBulktblReg_ServicesList(IEnumerable<tblReg_ServicesList> objtblReg_ServicesList);
void UpdatetblReg_ServicesList(tblReg_ServicesList objtblReg_ServicesList);
void DeletetblReg_ServicesList(tblReg_ServicesList objtblReg_ServicesList);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
