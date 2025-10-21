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
public interface ItblTHQ_DHQFacilityOutLookService : IDisposable
{
 IEnumerable<tblTHQ_DHQFacilityOutLook> GettblTHQ_DHQFacilityOutLooks();
IQueryable<tblTHQ_DHQFacilityOutLook> GettblTHQ_DHQFacilityOutLooks(Expression<Func<tblTHQ_DHQFacilityOutLook, bool>> where);
tblTHQ_DHQFacilityOutLook GettblTHQ_DHQFacilityOutLookById(int id);
void InserttblTHQ_DHQFacilityOutLook(tblTHQ_DHQFacilityOutLook objtblTHQ_DHQFacilityOutLook);
void InsertBulktblTHQ_DHQFacilityOutLook(IEnumerable<tblTHQ_DHQFacilityOutLook> objtblTHQ_DHQFacilityOutLook);
void UpdatetblTHQ_DHQFacilityOutLook(tblTHQ_DHQFacilityOutLook objtblTHQ_DHQFacilityOutLook);
void DeletetblTHQ_DHQFacilityOutLook(tblTHQ_DHQFacilityOutLook objtblTHQ_DHQFacilityOutLook);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
