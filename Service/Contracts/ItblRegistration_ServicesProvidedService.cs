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
public interface ItblRegistration_ServicesProvidedService : IDisposable
{
 IEnumerable<tblRegistration_ServicesProvided> GettblRegistration_ServicesProvideds();
IQueryable<tblRegistration_ServicesProvided> GettblRegistration_ServicesProvideds(Expression<Func<tblRegistration_ServicesProvided, bool>> where);
tblRegistration_ServicesProvided GettblRegistration_ServicesProvidedById(int id);
void InserttblRegistration_ServicesProvided(tblRegistration_ServicesProvided objtblRegistration_ServicesProvided);
void InsertBulktblRegistration_ServicesProvided(IEnumerable<tblRegistration_ServicesProvided> objtblRegistration_ServicesProvided);
void UpdatetblRegistration_ServicesProvided(tblRegistration_ServicesProvided objtblRegistration_ServicesProvided);
void DeletetblRegistration_ServicesProvided(tblRegistration_ServicesProvided objtblRegistration_ServicesProvided);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
