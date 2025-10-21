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
public interface ItblBOCReferralToService : IDisposable
{
 IEnumerable<tblBOCReferralTo> GettblBOCReferralTos();
IQueryable<tblBOCReferralTo> GettblBOCReferralTos(Expression<Func<tblBOCReferralTo, bool>> where);
tblBOCReferralTo GettblBOCReferralToById(int id);
void InserttblBOCReferralTo(tblBOCReferralTo objtblBOCReferralTo);
void InsertBulktblBOCReferralTo(IEnumerable<tblBOCReferralTo> objtblBOCReferralTo);
void UpdatetblBOCReferralTo(tblBOCReferralTo objtblBOCReferralTo);
void DeletetblBOCReferralTo(tblBOCReferralTo objtblBOCReferralTo);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
