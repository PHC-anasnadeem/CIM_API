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
public interface ItblHCE_ManagementService : IDisposable
{
 IEnumerable<tblHCE_Management> GettblHCE_Managements();
IQueryable<tblHCE_Management> GettblHCE_Managements(Expression<Func<tblHCE_Management, bool>> where);
tblHCE_Management GettblHCE_ManagementById(int id);
void InserttblHCE_Management(tblHCE_Management objtblHCE_Management);
void InsertBulktblHCE_Management(IEnumerable<tblHCE_Management> objtblHCE_Management);
void UpdatetblHCE_Management(tblHCE_Management objtblHCE_Management);
void DeletetblHCE_Management(tblHCE_Management objtblHCE_Management);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
