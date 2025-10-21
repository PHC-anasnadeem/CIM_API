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
public interface ItblPhcRegistration_MachineryService : IDisposable
{
 IEnumerable<tblPhcRegistration_Machinery> GettblPhcRegistration_Machinerys();
IQueryable<tblPhcRegistration_Machinery> GettblPhcRegistration_Machinerys(Expression<Func<tblPhcRegistration_Machinery, bool>> where);
tblPhcRegistration_Machinery GettblPhcRegistration_MachineryById(int id);
void InserttblPhcRegistration_Machinery(tblPhcRegistration_Machinery objtblPhcRegistration_Machinery);
void InsertBulktblPhcRegistration_Machinery(IEnumerable<tblPhcRegistration_Machinery> objtblPhcRegistration_Machinery);
void UpdatetblPhcRegistration_Machinery(tblPhcRegistration_Machinery objtblPhcRegistration_Machinery);
void DeletetblPhcRegistration_Machinery(tblPhcRegistration_Machinery objtblPhcRegistration_Machinery);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
