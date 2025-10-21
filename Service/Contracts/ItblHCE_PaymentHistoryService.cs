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
public interface ItblHCE_PaymentHistoryService : IDisposable
{
 IEnumerable<tblHCE_PaymentHistory> GettblHCE_PaymentHistorys();
IQueryable<tblHCE_PaymentHistory> GettblHCE_PaymentHistorys(Expression<Func<tblHCE_PaymentHistory, bool>> where);
tblHCE_PaymentHistory GettblHCE_PaymentHistoryById(int id);
void InserttblHCE_PaymentHistory(tblHCE_PaymentHistory objtblHCE_PaymentHistory);
void InsertBulktblHCE_PaymentHistory(IEnumerable<tblHCE_PaymentHistory> objtblHCE_PaymentHistory);
void UpdatetblHCE_PaymentHistory(tblHCE_PaymentHistory objtblHCE_PaymentHistory);
void DeletetblHCE_PaymentHistory(tblHCE_PaymentHistory objtblHCE_PaymentHistory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
