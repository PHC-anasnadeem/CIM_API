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
public interface ItblActionAgainstQuack_Web_TransService : IDisposable
{
 IEnumerable<tblActionAgainstQuack_Web_Trans> GettblActionAgainstQuack_Web_Transs();
IQueryable<tblActionAgainstQuack_Web_Trans> GettblActionAgainstQuack_Web_Transs(Expression<Func<tblActionAgainstQuack_Web_Trans, bool>> where);
tblActionAgainstQuack_Web_Trans GettblActionAgainstQuack_Web_TransById(int id);
void InserttblActionAgainstQuack_Web_Trans(tblActionAgainstQuack_Web_Trans objtblActionAgainstQuack_Web_Trans);
void InsertBulktblActionAgainstQuack_Web_Trans(IEnumerable<tblActionAgainstQuack_Web_Trans> objtblActionAgainstQuack_Web_Trans);
void UpdatetblActionAgainstQuack_Web_Trans(tblActionAgainstQuack_Web_Trans objtblActionAgainstQuack_Web_Trans);
void DeletetblActionAgainstQuack_Web_Trans(tblActionAgainstQuack_Web_Trans objtblActionAgainstQuack_Web_Trans);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
