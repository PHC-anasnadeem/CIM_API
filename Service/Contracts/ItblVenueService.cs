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
public interface ItblVenueService : IDisposable
{
 IEnumerable<tblVenue> GettblVenues();
IQueryable<tblVenue> GettblVenues(Expression<Func<tblVenue, bool>> where);
tblVenue GettblVenueById(int id);
void InserttblVenue(tblVenue objtblVenue);
void InsertBulktblVenue(IEnumerable<tblVenue> objtblVenue);
void UpdatetblVenue(tblVenue objtblVenue);
void DeletetblVenue(tblVenue objtblVenue);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
