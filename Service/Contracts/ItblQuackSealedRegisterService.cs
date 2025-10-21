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
public interface ItblQuackSealedRegisterService : IDisposable
{
 IEnumerable<tblQuackSealedRegister> GettblQuackSealedRegisters();
IQueryable<tblQuackSealedRegister> GettblQuackSealedRegisters(Expression<Func<tblQuackSealedRegister, bool>> where);
tblQuackSealedRegister GettblQuackSealedRegisterById(int id);
void InserttblQuackSealedRegister(tblQuackSealedRegister objtblQuackSealedRegister);
void InsertBulktblQuackSealedRegister(IEnumerable<tblQuackSealedRegister> objtblQuackSealedRegister);
void UpdatetblQuackSealedRegister(tblQuackSealedRegister objtblQuackSealedRegister);
void DeletetblQuackSealedRegister(tblQuackSealedRegister objtblQuackSealedRegister);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
