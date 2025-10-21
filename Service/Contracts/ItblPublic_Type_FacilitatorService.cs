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
public interface ItblPublic_Type_FacilitatorService : IDisposable
{
 IEnumerable<tblPublic_Type_Facilitator> GettblPublic_Type_Facilitators();
IQueryable<tblPublic_Type_Facilitator> GettblPublic_Type_Facilitators(Expression<Func<tblPublic_Type_Facilitator, bool>> where);
tblPublic_Type_Facilitator GettblPublic_Type_FacilitatorById(int id);
void InserttblPublic_Type_Facilitator(tblPublic_Type_Facilitator objtblPublic_Type_Facilitator);
void InsertBulktblPublic_Type_Facilitator(IEnumerable<tblPublic_Type_Facilitator> objtblPublic_Type_Facilitator);
void UpdatetblPublic_Type_Facilitator(tblPublic_Type_Facilitator objtblPublic_Type_Facilitator);
void DeletetblPublic_Type_Facilitator(tblPublic_Type_Facilitator objtblPublic_Type_Facilitator);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
