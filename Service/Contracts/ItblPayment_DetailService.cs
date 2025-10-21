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
public interface ItblPayment_DetailService : IDisposable
{
 IEnumerable<tblPayment_Detail> GettblPayment_Details();
IQueryable<tblPayment_Detail> GettblPayment_Details(Expression<Func<tblPayment_Detail, bool>> where);
tblPayment_Detail GettblPayment_DetailById(int id);
void InserttblPayment_Detail(tblPayment_Detail objtblPayment_Detail);
void InsertBulktblPayment_Detail(IEnumerable<tblPayment_Detail> objtblPayment_Detail);
void UpdatetblPayment_Detail(tblPayment_Detail objtblPayment_Detail);
void DeletetblPayment_Detail(tblPayment_Detail objtblPayment_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
