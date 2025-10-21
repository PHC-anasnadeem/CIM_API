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
public interface Ivw_GetAllQuackSealedRegisteredService : IDisposable
{
 IEnumerable<vw_GetAllQuackSealedRegistered> Getvw_GetAllQuackSealedRegistereds();
IQueryable<vw_GetAllQuackSealedRegistered> Getvw_GetAllQuackSealedRegistereds(Expression<Func<vw_GetAllQuackSealedRegistered, bool>> where);
vw_GetAllQuackSealedRegistered Getvw_GetAllQuackSealedRegisteredById(int id);
void Insertvw_GetAllQuackSealedRegistered(vw_GetAllQuackSealedRegistered objvw_GetAllQuackSealedRegistered);
void InsertBulkvw_GetAllQuackSealedRegistered(IEnumerable<vw_GetAllQuackSealedRegistered> objvw_GetAllQuackSealedRegistered);
void Updatevw_GetAllQuackSealedRegistered(vw_GetAllQuackSealedRegistered objvw_GetAllQuackSealedRegistered);
void Deletevw_GetAllQuackSealedRegistered(vw_GetAllQuackSealedRegistered objvw_GetAllQuackSealedRegistered);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
