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
public interface ItblHce_StaffService : IDisposable
{
 IEnumerable<tblHce_Staff> GettblHce_Staffs();
IQueryable<tblHce_Staff> GettblHce_Staffs(Expression<Func<tblHce_Staff, bool>> where);
tblHce_Staff GettblHce_StaffById(int id);
void InserttblHce_Staff(tblHce_Staff objtblHce_Staff);
void InsertBulktblHce_Staff(IEnumerable<tblHce_Staff> objtblHce_Staff);
void UpdatetblHce_Staff(tblHce_Staff objtblHce_Staff);
void DeletetblHce_Staff(tblHce_Staff objtblHce_Staff);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
