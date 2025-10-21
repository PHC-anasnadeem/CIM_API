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
public interface ItblComplaintLossService : IDisposable
{
 IEnumerable<tblComplaintLoss> GettblComplaintLosss();
IQueryable<tblComplaintLoss> GettblComplaintLosss(Expression<Func<tblComplaintLoss, bool>> where);
tblComplaintLoss GettblComplaintLossById(int id);
void InserttblComplaintLoss(tblComplaintLoss objtblComplaintLoss);
void InsertBulktblComplaintLoss(IEnumerable<tblComplaintLoss> objtblComplaintLoss);
void UpdatetblComplaintLoss(tblComplaintLoss objtblComplaintLoss);
void DeletetblComplaintLoss(tblComplaintLoss objtblComplaintLoss);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
