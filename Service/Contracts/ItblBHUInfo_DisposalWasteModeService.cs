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
public interface ItblBHUInfo_DisposalWasteModeService : IDisposable
{
 IEnumerable<tblBHUInfo_DisposalWasteMode> GettblBHUInfo_DisposalWasteModes();
IQueryable<tblBHUInfo_DisposalWasteMode> GettblBHUInfo_DisposalWasteModes(Expression<Func<tblBHUInfo_DisposalWasteMode, bool>> where);
tblBHUInfo_DisposalWasteMode GettblBHUInfo_DisposalWasteModeById(int id);
void InserttblBHUInfo_DisposalWasteMode(tblBHUInfo_DisposalWasteMode objtblBHUInfo_DisposalWasteMode);
void InsertBulktblBHUInfo_DisposalWasteMode(IEnumerable<tblBHUInfo_DisposalWasteMode> objtblBHUInfo_DisposalWasteMode);
void UpdatetblBHUInfo_DisposalWasteMode(tblBHUInfo_DisposalWasteMode objtblBHUInfo_DisposalWasteMode);
void DeletetblBHUInfo_DisposalWasteMode(tblBHUInfo_DisposalWasteMode objtblBHUInfo_DisposalWasteMode);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
