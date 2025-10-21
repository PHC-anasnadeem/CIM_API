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
public interface ItblHCSPLegalDecided_PendingCasesService : IDisposable
{
 IEnumerable<tblHCSPLegalDecided_PendingCases> GettblHCSPLegalDecided_PendingCasess();
IQueryable<tblHCSPLegalDecided_PendingCases> GettblHCSPLegalDecided_PendingCasess(Expression<Func<tblHCSPLegalDecided_PendingCases, bool>> where);
tblHCSPLegalDecided_PendingCases GettblHCSPLegalDecided_PendingCasesById(int id);
void InserttblHCSPLegalDecided_PendingCases(tblHCSPLegalDecided_PendingCases objtblHCSPLegalDecided_PendingCases);
void InsertBulktblHCSPLegalDecided_PendingCases(IEnumerable<tblHCSPLegalDecided_PendingCases> objtblHCSPLegalDecided_PendingCases);
void UpdatetblHCSPLegalDecided_PendingCases(tblHCSPLegalDecided_PendingCases objtblHCSPLegalDecided_PendingCases);
void DeletetblHCSPLegalDecided_PendingCases(tblHCSPLegalDecided_PendingCases objtblHCSPLegalDecided_PendingCases);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
