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
public interface ItblHearingDate28thJan21Service : IDisposable
{
 IEnumerable<tblHearingDate28thJan21> GettblHearingDate28thJan21s();
IQueryable<tblHearingDate28thJan21> GettblHearingDate28thJan21s(Expression<Func<tblHearingDate28thJan21, bool>> where);
tblHearingDate28thJan21 GettblHearingDate28thJan21ById(int id);
void InserttblHearingDate28thJan21(tblHearingDate28thJan21 objtblHearingDate28thJan21);
void InsertBulktblHearingDate28thJan21(IEnumerable<tblHearingDate28thJan21> objtblHearingDate28thJan21);
void UpdatetblHearingDate28thJan21(tblHearingDate28thJan21 objtblHearingDate28thJan21);
void DeletetblHearingDate28thJan21(tblHearingDate28thJan21 objtblHearingDate28thJan21);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
