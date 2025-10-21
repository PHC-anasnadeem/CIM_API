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
public interface ItblPHCPaymentBankService : IDisposable
{
 IEnumerable<tblPHCPaymentBank> GettblPHCPaymentBanks();
IQueryable<tblPHCPaymentBank> GettblPHCPaymentBanks(Expression<Func<tblPHCPaymentBank, bool>> where);
tblPHCPaymentBank GettblPHCPaymentBankById(int id);
void InserttblPHCPaymentBank(tblPHCPaymentBank objtblPHCPaymentBank);
void InsertBulktblPHCPaymentBank(IEnumerable<tblPHCPaymentBank> objtblPHCPaymentBank);
void UpdatetblPHCPaymentBank(tblPHCPaymentBank objtblPHCPaymentBank);
void DeletetblPHCPaymentBank(tblPHCPaymentBank objtblPHCPaymentBank);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
