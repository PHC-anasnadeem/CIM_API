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
public interface ItblTHQ_DHQInfo_DisposalWasteModeService : IDisposable
{
 IEnumerable<tblTHQ_DHQInfo_DisposalWasteMode> GettblTHQ_DHQInfo_DisposalWasteModes();
IQueryable<tblTHQ_DHQInfo_DisposalWasteMode> GettblTHQ_DHQInfo_DisposalWasteModes(Expression<Func<tblTHQ_DHQInfo_DisposalWasteMode, bool>> where);
tblTHQ_DHQInfo_DisposalWasteMode GettblTHQ_DHQInfo_DisposalWasteModeById(int id);
void InserttblTHQ_DHQInfo_DisposalWasteMode(tblTHQ_DHQInfo_DisposalWasteMode objtblTHQ_DHQInfo_DisposalWasteMode);
void InsertBulktblTHQ_DHQInfo_DisposalWasteMode(IEnumerable<tblTHQ_DHQInfo_DisposalWasteMode> objtblTHQ_DHQInfo_DisposalWasteMode);
void UpdatetblTHQ_DHQInfo_DisposalWasteMode(tblTHQ_DHQInfo_DisposalWasteMode objtblTHQ_DHQInfo_DisposalWasteMode);
void DeletetblTHQ_DHQInfo_DisposalWasteMode(tblTHQ_DHQInfo_DisposalWasteMode objtblTHQ_DHQInfo_DisposalWasteMode);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
