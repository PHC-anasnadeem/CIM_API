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
public interface ItblTHQ_DHQInfo_FacilityOutLookService : IDisposable
{
 IEnumerable<tblTHQ_DHQInfo_FacilityOutLook> GettblTHQ_DHQInfo_FacilityOutLooks();
IQueryable<tblTHQ_DHQInfo_FacilityOutLook> GettblTHQ_DHQInfo_FacilityOutLooks(Expression<Func<tblTHQ_DHQInfo_FacilityOutLook, bool>> where);
tblTHQ_DHQInfo_FacilityOutLook GettblTHQ_DHQInfo_FacilityOutLookById(int id);
void InserttblTHQ_DHQInfo_FacilityOutLook(tblTHQ_DHQInfo_FacilityOutLook objtblTHQ_DHQInfo_FacilityOutLook);
void InsertBulktblTHQ_DHQInfo_FacilityOutLook(IEnumerable<tblTHQ_DHQInfo_FacilityOutLook> objtblTHQ_DHQInfo_FacilityOutLook);
void UpdatetblTHQ_DHQInfo_FacilityOutLook(tblTHQ_DHQInfo_FacilityOutLook objtblTHQ_DHQInfo_FacilityOutLook);
void DeletetblTHQ_DHQInfo_FacilityOutLook(tblTHQ_DHQInfo_FacilityOutLook objtblTHQ_DHQInfo_FacilityOutLook);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
