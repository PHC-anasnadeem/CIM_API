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
public interface ItblInspectionSurvayerService : IDisposable
{
 IEnumerable<tblInspectionSurvayer> GettblInspectionSurvayers();
IQueryable<tblInspectionSurvayer> GettblInspectionSurvayers(Expression<Func<tblInspectionSurvayer, bool>> where);
tblInspectionSurvayer GettblInspectionSurvayerById(int id);
void InserttblInspectionSurvayer(tblInspectionSurvayer objtblInspectionSurvayer);
void InsertBulktblInspectionSurvayer(IEnumerable<tblInspectionSurvayer> objtblInspectionSurvayer);
void UpdatetblInspectionSurvayer(tblInspectionSurvayer objtblInspectionSurvayer);
void DeletetblInspectionSurvayer(tblInspectionSurvayer objtblInspectionSurvayer);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
