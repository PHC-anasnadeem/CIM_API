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
public interface ItblLoginDetailService : IDisposable
{
 IEnumerable<tblLoginDetail> GettblLoginDetails();
IQueryable<tblLoginDetail> GettblLoginDetails(Expression<Func<tblLoginDetail, bool>> where);
tblLoginDetail GettblLoginDetailById(int id);
void InserttblLoginDetail(tblLoginDetail objtblLoginDetail);
void InsertBulktblLoginDetail(IEnumerable<tblLoginDetail> objtblLoginDetail);
void UpdatetblLoginDetail(tblLoginDetail objtblLoginDetail);
void DeletetblLoginDetail(tblLoginDetail objtblLoginDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
