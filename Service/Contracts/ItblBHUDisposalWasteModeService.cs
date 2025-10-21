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
public interface ItblBHUDisposalWasteModeService : IDisposable
{
 IEnumerable<tblBHUDisposalWasteMode> GettblBHUDisposalWasteModes();
IQueryable<tblBHUDisposalWasteMode> GettblBHUDisposalWasteModes(Expression<Func<tblBHUDisposalWasteMode, bool>> where);
tblBHUDisposalWasteMode GettblBHUDisposalWasteModeById(int id);
void InserttblBHUDisposalWasteMode(tblBHUDisposalWasteMode objtblBHUDisposalWasteMode);
void InsertBulktblBHUDisposalWasteMode(IEnumerable<tblBHUDisposalWasteMode> objtblBHUDisposalWasteMode);
void UpdatetblBHUDisposalWasteMode(tblBHUDisposalWasteMode objtblBHUDisposalWasteMode);
void DeletetblBHUDisposalWasteMode(tblBHUDisposalWasteMode objtblBHUDisposalWasteMode);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
