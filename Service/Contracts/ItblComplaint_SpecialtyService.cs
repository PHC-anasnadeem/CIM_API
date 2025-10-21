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
public interface ItblComplaint_SpecialtyService : IDisposable
{
 IEnumerable<tblComplaint_Specialty> GettblComplaint_Specialtys();
IQueryable<tblComplaint_Specialty> GettblComplaint_Specialtys(Expression<Func<tblComplaint_Specialty, bool>> where);
tblComplaint_Specialty GettblComplaint_SpecialtyById(int id);
void InserttblComplaint_Specialty(tblComplaint_Specialty objtblComplaint_Specialty);
void InsertBulktblComplaint_Specialty(IEnumerable<tblComplaint_Specialty> objtblComplaint_Specialty);
void UpdatetblComplaint_Specialty(tblComplaint_Specialty objtblComplaint_Specialty);
void DeletetblComplaint_Specialty(tblComplaint_Specialty objtblComplaint_Specialty);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
