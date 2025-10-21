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
public interface ItblHearing_ProsecutionService : IDisposable
{
 IEnumerable<tblHearing_Prosecution> GettblHearing_Prosecutions();
IQueryable<tblHearing_Prosecution> GettblHearing_Prosecutions(Expression<Func<tblHearing_Prosecution, bool>> where);
tblHearing_Prosecution GettblHearing_ProsecutionById(int id);
void InserttblHearing_Prosecution(tblHearing_Prosecution objtblHearing_Prosecution);
void InsertBulktblHearing_Prosecution(IEnumerable<tblHearing_Prosecution> objtblHearing_Prosecution);
void UpdatetblHearing_Prosecution(tblHearing_Prosecution objtblHearing_Prosecution);
void DeletetblHearing_Prosecution(tblHearing_Prosecution objtblHearing_Prosecution);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
