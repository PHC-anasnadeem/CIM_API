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
public interface ItblHCSP_RRCertIssuedDetailService : IDisposable
{
 IEnumerable<tblHCSP_RRCertIssuedDetail> GettblHCSP_RRCertIssuedDetails();
IQueryable<tblHCSP_RRCertIssuedDetail> GettblHCSP_RRCertIssuedDetails(Expression<Func<tblHCSP_RRCertIssuedDetail, bool>> where);
tblHCSP_RRCertIssuedDetail GettblHCSP_RRCertIssuedDetailById(int id);
void InserttblHCSP_RRCertIssuedDetail(tblHCSP_RRCertIssuedDetail objtblHCSP_RRCertIssuedDetail);
void InsertBulktblHCSP_RRCertIssuedDetail(IEnumerable<tblHCSP_RRCertIssuedDetail> objtblHCSP_RRCertIssuedDetail);
void UpdatetblHCSP_RRCertIssuedDetail(tblHCSP_RRCertIssuedDetail objtblHCSP_RRCertIssuedDetail);
void DeletetblHCSP_RRCertIssuedDetail(tblHCSP_RRCertIssuedDetail objtblHCSP_RRCertIssuedDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
