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
public interface Ivw_GetAllQuackSealedRegisterService : IDisposable
{
 IEnumerable<vw_GetAllQuackSealedRegister> Getvw_GetAllQuackSealedRegisters();
IQueryable<vw_GetAllQuackSealedRegister> Getvw_GetAllQuackSealedRegisters(Expression<Func<vw_GetAllQuackSealedRegister, bool>> where);
vw_GetAllQuackSealedRegister Getvw_GetAllQuackSealedRegisterById(int id);
void Insertvw_GetAllQuackSealedRegister(vw_GetAllQuackSealedRegister objvw_GetAllQuackSealedRegister);
void InsertBulkvw_GetAllQuackSealedRegister(IEnumerable<vw_GetAllQuackSealedRegister> objvw_GetAllQuackSealedRegister);
void Updatevw_GetAllQuackSealedRegister(vw_GetAllQuackSealedRegister objvw_GetAllQuackSealedRegister);
void Deletevw_GetAllQuackSealedRegister(vw_GetAllQuackSealedRegister objvw_GetAllQuackSealedRegister);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
