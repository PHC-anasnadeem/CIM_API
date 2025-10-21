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
public interface ItblHospital_Charges_Covid19Service : IDisposable
{
 IEnumerable<tblHospital_Charges_Covid19> GettblHospital_Charges_Covid19s();
IQueryable<tblHospital_Charges_Covid19> GettblHospital_Charges_Covid19s(Expression<Func<tblHospital_Charges_Covid19, bool>> where);
tblHospital_Charges_Covid19 GettblHospital_Charges_Covid19ById(int id);
void InserttblHospital_Charges_Covid19(tblHospital_Charges_Covid19 objtblHospital_Charges_Covid19);
void InsertBulktblHospital_Charges_Covid19(IEnumerable<tblHospital_Charges_Covid19> objtblHospital_Charges_Covid19);
void UpdatetblHospital_Charges_Covid19(tblHospital_Charges_Covid19 objtblHospital_Charges_Covid19);
void DeletetblHospital_Charges_Covid19(tblHospital_Charges_Covid19 objtblHospital_Charges_Covid19);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
