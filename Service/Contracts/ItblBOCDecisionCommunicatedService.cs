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
public interface ItblBOCDecisionCommunicatedService : IDisposable
{
 IEnumerable<tblBOCDecisionCommunicated> GettblBOCDecisionCommunicateds();
IQueryable<tblBOCDecisionCommunicated> GettblBOCDecisionCommunicateds(Expression<Func<tblBOCDecisionCommunicated, bool>> where);
tblBOCDecisionCommunicated GettblBOCDecisionCommunicatedById(int id);
void InserttblBOCDecisionCommunicated(tblBOCDecisionCommunicated objtblBOCDecisionCommunicated);
void InsertBulktblBOCDecisionCommunicated(IEnumerable<tblBOCDecisionCommunicated> objtblBOCDecisionCommunicated);
void UpdatetblBOCDecisionCommunicated(tblBOCDecisionCommunicated objtblBOCDecisionCommunicated);
void DeletetblBOCDecisionCommunicated(tblBOCDecisionCommunicated objtblBOCDecisionCommunicated);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
