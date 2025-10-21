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
public interface ItblStaffDetail_TransanctionService : IDisposable
{
 IEnumerable<tblStaffDetail_Transanction> GettblStaffDetail_Transanctions();
IQueryable<tblStaffDetail_Transanction> GettblStaffDetail_Transanctions(Expression<Func<tblStaffDetail_Transanction, bool>> where);
tblStaffDetail_Transanction GettblStaffDetail_TransanctionById(int id);
void InserttblStaffDetail_Transanction(tblStaffDetail_Transanction objtblStaffDetail_Transanction);
void InsertBulktblStaffDetail_Transanction(IEnumerable<tblStaffDetail_Transanction> objtblStaffDetail_Transanction);
void UpdatetblStaffDetail_Transanction(tblStaffDetail_Transanction objtblStaffDetail_Transanction);
void DeletetblStaffDetail_Transanction(tblStaffDetail_Transanction objtblStaffDetail_Transanction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
