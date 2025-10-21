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
public interface ItblHce_OffsiteService : IDisposable
{
 IEnumerable<tblHce_Offsite> GettblHce_Offsites();
IQueryable<tblHce_Offsite> GettblHce_Offsites(Expression<Func<tblHce_Offsite, bool>> where);
tblHce_Offsite GettblHce_OffsiteById(int id);
void InserttblHce_Offsite(tblHce_Offsite objtblHce_Offsite);
void InsertBulktblHce_Offsite(IEnumerable<tblHce_Offsite> objtblHce_Offsite);
void UpdatetblHce_Offsite(tblHce_Offsite objtblHce_Offsite);
void DeletetblHce_Offsite(tblHce_Offsite objtblHce_Offsite);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
