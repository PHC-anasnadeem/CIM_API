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
public interface ItbTHQ_DHQInfo_StaffResidenceService : IDisposable
{
 IEnumerable<tbTHQ_DHQInfo_StaffResidence> GettbTHQ_DHQInfo_StaffResidences();
IQueryable<tbTHQ_DHQInfo_StaffResidence> GettbTHQ_DHQInfo_StaffResidences(Expression<Func<tbTHQ_DHQInfo_StaffResidence, bool>> where);
tbTHQ_DHQInfo_StaffResidence GettbTHQ_DHQInfo_StaffResidenceById(int id);
void InserttbTHQ_DHQInfo_StaffResidence(tbTHQ_DHQInfo_StaffResidence objtbTHQ_DHQInfo_StaffResidence);
void InsertBulktbTHQ_DHQInfo_StaffResidence(IEnumerable<tbTHQ_DHQInfo_StaffResidence> objtbTHQ_DHQInfo_StaffResidence);
void UpdatetbTHQ_DHQInfo_StaffResidence(tbTHQ_DHQInfo_StaffResidence objtbTHQ_DHQInfo_StaffResidence);
void DeletetbTHQ_DHQInfo_StaffResidence(tbTHQ_DHQInfo_StaffResidence objtbTHQ_DHQInfo_StaffResidence);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
