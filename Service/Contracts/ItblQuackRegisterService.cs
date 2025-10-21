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
public interface ItblQuackRegisterService : IDisposable
{
 IEnumerable<tblQuackRegister> GettblQuackRegisters();
IQueryable<tblQuackRegister> GettblQuackRegisters(Expression<Func<tblQuackRegister, bool>> where);
tblQuackRegister GettblQuackRegisterById(int id);
void InserttblQuackRegister(tblQuackRegister objtblQuackRegister);
void InsertBulktblQuackRegister(IEnumerable<tblQuackRegister> objtblQuackRegister);
void UpdatetblQuackRegister(tblQuackRegister objtblQuackRegister);
void DeletetblQuackRegister(tblQuackRegister objtblQuackRegister);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
