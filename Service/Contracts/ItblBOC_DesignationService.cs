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
public interface ItblBOC_DesignationService : IDisposable
{
 IEnumerable<tblBOC_Designation> GettblBOC_Designations();
IQueryable<tblBOC_Designation> GettblBOC_Designations(Expression<Func<tblBOC_Designation, bool>> where);
tblBOC_Designation GettblBOC_DesignationById(int id);
void InserttblBOC_Designation(tblBOC_Designation objtblBOC_Designation);
void InsertBulktblBOC_Designation(IEnumerable<tblBOC_Designation> objtblBOC_Designation);
void UpdatetblBOC_Designation(tblBOC_Designation objtblBOC_Designation);
void DeletetblBOC_Designation(tblBOC_Designation objtblBOC_Designation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
