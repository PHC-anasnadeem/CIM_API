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
public interface ItblQuackSealedRegisterTotalService : IDisposable
{
 IEnumerable<tblQuackSealedRegisterTotal> GettblQuackSealedRegisterTotals();
IQueryable<tblQuackSealedRegisterTotal> GettblQuackSealedRegisterTotals(Expression<Func<tblQuackSealedRegisterTotal, bool>> where);
tblQuackSealedRegisterTotal GettblQuackSealedRegisterTotalById(int id);
void InserttblQuackSealedRegisterTotal(tblQuackSealedRegisterTotal objtblQuackSealedRegisterTotal);
void InsertBulktblQuackSealedRegisterTotal(IEnumerable<tblQuackSealedRegisterTotal> objtblQuackSealedRegisterTotal);
void UpdatetblQuackSealedRegisterTotal(tblQuackSealedRegisterTotal objtblQuackSealedRegisterTotal);
void DeletetblQuackSealedRegisterTotal(tblQuackSealedRegisterTotal objtblQuackSealedRegisterTotal);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
