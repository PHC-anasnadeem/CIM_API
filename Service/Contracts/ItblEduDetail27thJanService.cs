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
public interface ItblEduDetail27thJanService : IDisposable
{
 IEnumerable<tblEduDetail27thJan> GettblEduDetail27thJans();
IQueryable<tblEduDetail27thJan> GettblEduDetail27thJans(Expression<Func<tblEduDetail27thJan, bool>> where);
tblEduDetail27thJan GettblEduDetail27thJanById(int id);
void InserttblEduDetail27thJan(tblEduDetail27thJan objtblEduDetail27thJan);
void InsertBulktblEduDetail27thJan(IEnumerable<tblEduDetail27thJan> objtblEduDetail27thJan);
void UpdatetblEduDetail27thJan(tblEduDetail27thJan objtblEduDetail27thJan);
void DeletetblEduDetail27thJan(tblEduDetail27thJan objtblEduDetail27thJan);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
