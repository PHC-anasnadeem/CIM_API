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
public interface ItblComplaintRecommendationService : IDisposable
{
 IEnumerable<tblComplaintRecommendation> GettblComplaintRecommendations();
IQueryable<tblComplaintRecommendation> GettblComplaintRecommendations(Expression<Func<tblComplaintRecommendation, bool>> where);
tblComplaintRecommendation GettblComplaintRecommendationById(int id);
void InserttblComplaintRecommendation(tblComplaintRecommendation objtblComplaintRecommendation);
void InsertBulktblComplaintRecommendation(IEnumerable<tblComplaintRecommendation> objtblComplaintRecommendation);
void UpdatetblComplaintRecommendation(tblComplaintRecommendation objtblComplaintRecommendation);
void DeletetblComplaintRecommendation(tblComplaintRecommendation objtblComplaintRecommendation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
