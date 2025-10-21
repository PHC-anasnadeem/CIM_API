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
public interface ItblMSDS_Downloaded_Documents_DetailService : IDisposable
{
 IEnumerable<tblMSDS_Downloaded_Documents_Detail> GettblMSDS_Downloaded_Documents_Details();
IQueryable<tblMSDS_Downloaded_Documents_Detail> GettblMSDS_Downloaded_Documents_Details(Expression<Func<tblMSDS_Downloaded_Documents_Detail, bool>> where);
tblMSDS_Downloaded_Documents_Detail GettblMSDS_Downloaded_Documents_DetailById(int id);
void InserttblMSDS_Downloaded_Documents_Detail(tblMSDS_Downloaded_Documents_Detail objtblMSDS_Downloaded_Documents_Detail);
void InsertBulktblMSDS_Downloaded_Documents_Detail(IEnumerable<tblMSDS_Downloaded_Documents_Detail> objtblMSDS_Downloaded_Documents_Detail);
void UpdatetblMSDS_Downloaded_Documents_Detail(tblMSDS_Downloaded_Documents_Detail objtblMSDS_Downloaded_Documents_Detail);
void DeletetblMSDS_Downloaded_Documents_Detail(tblMSDS_Downloaded_Documents_Detail objtblMSDS_Downloaded_Documents_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
