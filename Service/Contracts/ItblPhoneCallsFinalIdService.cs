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
public interface ItblPhoneCallsFinalIdService : IDisposable
{
 IEnumerable<tblPhoneCallsFinalId> GettblPhoneCallsFinalIds();
IQueryable<tblPhoneCallsFinalId> GettblPhoneCallsFinalIds(Expression<Func<tblPhoneCallsFinalId, bool>> where);
tblPhoneCallsFinalId GettblPhoneCallsFinalIdById(int id);
void InserttblPhoneCallsFinalId(tblPhoneCallsFinalId objtblPhoneCallsFinalId);
void InsertBulktblPhoneCallsFinalId(IEnumerable<tblPhoneCallsFinalId> objtblPhoneCallsFinalId);
void UpdatetblPhoneCallsFinalId(tblPhoneCallsFinalId objtblPhoneCallsFinalId);
void DeletetblPhoneCallsFinalId(tblPhoneCallsFinalId objtblPhoneCallsFinalId);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
