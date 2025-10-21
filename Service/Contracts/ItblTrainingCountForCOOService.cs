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
public interface ItblTrainingCountForCOOService : IDisposable
{
 IEnumerable<tblTrainingCountForCOO> GettblTrainingCountForCOOs();
IQueryable<tblTrainingCountForCOO> GettblTrainingCountForCOOs(Expression<Func<tblTrainingCountForCOO, bool>> where);
tblTrainingCountForCOO GettblTrainingCountForCOOById(int id);
void InserttblTrainingCountForCOO(tblTrainingCountForCOO objtblTrainingCountForCOO);
void InsertBulktblTrainingCountForCOO(IEnumerable<tblTrainingCountForCOO> objtblTrainingCountForCOO);
void UpdatetblTrainingCountForCOO(tblTrainingCountForCOO objtblTrainingCountForCOO);
void DeletetblTrainingCountForCOO(tblTrainingCountForCOO objtblTrainingCountForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
