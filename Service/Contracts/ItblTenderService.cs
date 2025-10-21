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
public interface ItblTenderService : IDisposable
{
 IEnumerable<tblTender> GettblTenders();
IQueryable<tblTender> GettblTenders(Expression<Func<tblTender, bool>> where);
tblTender GettblTenderById(int id);
void InserttblTender(tblTender objtblTender);
void InsertBulktblTender(IEnumerable<tblTender> objtblTender);
void UpdatetblTender(tblTender objtblTender);
void DeletetblTender(tblTender objtblTender);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
