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
public interface ItblTHQ_DHQDisposalWasteModeService : IDisposable
{
 IEnumerable<tblTHQ_DHQDisposalWasteMode> GettblTHQ_DHQDisposalWasteModes();
IQueryable<tblTHQ_DHQDisposalWasteMode> GettblTHQ_DHQDisposalWasteModes(Expression<Func<tblTHQ_DHQDisposalWasteMode, bool>> where);
tblTHQ_DHQDisposalWasteMode GettblTHQ_DHQDisposalWasteModeById(int id);
void InserttblTHQ_DHQDisposalWasteMode(tblTHQ_DHQDisposalWasteMode objtblTHQ_DHQDisposalWasteMode);
void InsertBulktblTHQ_DHQDisposalWasteMode(IEnumerable<tblTHQ_DHQDisposalWasteMode> objtblTHQ_DHQDisposalWasteMode);
void UpdatetblTHQ_DHQDisposalWasteMode(tblTHQ_DHQDisposalWasteMode objtblTHQ_DHQDisposalWasteMode);
void DeletetblTHQ_DHQDisposalWasteMode(tblTHQ_DHQDisposalWasteMode objtblTHQ_DHQDisposalWasteMode);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
