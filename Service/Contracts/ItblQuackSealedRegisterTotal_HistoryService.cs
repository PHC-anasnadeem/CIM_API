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
public interface ItblQuackSealedRegisterTotal_HistoryService : IDisposable
{
 IEnumerable<tblQuackSealedRegisterTotal_History> GettblQuackSealedRegisterTotal_Historys();
IQueryable<tblQuackSealedRegisterTotal_History> GettblQuackSealedRegisterTotal_Historys(Expression<Func<tblQuackSealedRegisterTotal_History, bool>> where);
tblQuackSealedRegisterTotal_History GettblQuackSealedRegisterTotal_HistoryById(int id);
void InserttblQuackSealedRegisterTotal_History(tblQuackSealedRegisterTotal_History objtblQuackSealedRegisterTotal_History);
void InsertBulktblQuackSealedRegisterTotal_History(IEnumerable<tblQuackSealedRegisterTotal_History> objtblQuackSealedRegisterTotal_History);
void UpdatetblQuackSealedRegisterTotal_History(tblQuackSealedRegisterTotal_History objtblQuackSealedRegisterTotal_History);
void DeletetblQuackSealedRegisterTotal_History(tblQuackSealedRegisterTotal_History objtblQuackSealedRegisterTotal_History);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
