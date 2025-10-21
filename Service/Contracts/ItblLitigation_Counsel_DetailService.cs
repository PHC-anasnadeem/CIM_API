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
public interface ItblLitigation_Counsel_DetailService : IDisposable
{
 IEnumerable<tblLitigation_Counsel_Detail> GettblLitigation_Counsel_Details();
IQueryable<tblLitigation_Counsel_Detail> GettblLitigation_Counsel_Details(Expression<Func<tblLitigation_Counsel_Detail, bool>> where);
tblLitigation_Counsel_Detail GettblLitigation_Counsel_DetailById(int id);
void InserttblLitigation_Counsel_Detail(tblLitigation_Counsel_Detail objtblLitigation_Counsel_Detail);
void InsertBulktblLitigation_Counsel_Detail(IEnumerable<tblLitigation_Counsel_Detail> objtblLitigation_Counsel_Detail);
void UpdatetblLitigation_Counsel_Detail(tblLitigation_Counsel_Detail objtblLitigation_Counsel_Detail);
void DeletetblLitigation_Counsel_Detail(tblLitigation_Counsel_Detail objtblLitigation_Counsel_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
