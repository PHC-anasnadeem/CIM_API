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
public interface ItblHCE_ServicesService : IDisposable
{
 IEnumerable<tblHCE_Services> GettblHCE_Servicess();
IQueryable<tblHCE_Services> GettblHCE_Servicess(Expression<Func<tblHCE_Services, bool>> where);
tblHCE_Services GettblHCE_ServicesById(int id);
void InserttblHCE_Services(tblHCE_Services objtblHCE_Services);
void InsertBulktblHCE_Services(IEnumerable<tblHCE_Services> objtblHCE_Services);
void UpdatetblHCE_Services(tblHCE_Services objtblHCE_Services);
void DeletetblHCE_Services(tblHCE_Services objtblHCE_Services);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
