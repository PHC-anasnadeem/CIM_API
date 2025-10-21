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
public interface ItblSpecialityService : IDisposable
{
 IEnumerable<tblSpeciality> GettblSpecialitys();
IQueryable<tblSpeciality> GettblSpecialitys(Expression<Func<tblSpeciality, bool>> where);
tblSpeciality GettblSpecialityById(int id);
void InserttblSpeciality(tblSpeciality objtblSpeciality);
void InsertBulktblSpeciality(IEnumerable<tblSpeciality> objtblSpeciality);
void UpdatetblSpeciality(tblSpeciality objtblSpeciality);
void DeletetblSpeciality(tblSpeciality objtblSpeciality);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
