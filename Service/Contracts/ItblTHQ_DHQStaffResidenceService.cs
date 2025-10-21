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
public interface ItblTHQ_DHQStaffResidenceService : IDisposable
{
 IEnumerable<tblTHQ_DHQStaffResidence> GettblTHQ_DHQStaffResidences();
IQueryable<tblTHQ_DHQStaffResidence> GettblTHQ_DHQStaffResidences(Expression<Func<tblTHQ_DHQStaffResidence, bool>> where);
tblTHQ_DHQStaffResidence GettblTHQ_DHQStaffResidenceById(int id);
void InserttblTHQ_DHQStaffResidence(tblTHQ_DHQStaffResidence objtblTHQ_DHQStaffResidence);
void InsertBulktblTHQ_DHQStaffResidence(IEnumerable<tblTHQ_DHQStaffResidence> objtblTHQ_DHQStaffResidence);
void UpdatetblTHQ_DHQStaffResidence(tblTHQ_DHQStaffResidence objtblTHQ_DHQStaffResidence);
void DeletetblTHQ_DHQStaffResidence(tblTHQ_DHQStaffResidence objtblTHQ_DHQStaffResidence);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
