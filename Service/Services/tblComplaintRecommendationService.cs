using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class tblComplaintRecommendationService : ItblComplaintRecommendationService
{
private readonly ItblComplaintRecommendationRepository _tblComplaintRecommendationRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintRecommendationService(ItblComplaintRecommendationRepository objtblComplaintRecommendationRepository, IUnitofWork unitOfWork)
{
 _tblComplaintRecommendationRepository = objtblComplaintRecommendationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintRecommendationService Members
public IEnumerable<tblComplaintRecommendation> GettblComplaintRecommendations()
{
 return _tblComplaintRecommendationRepository.GetAll();
}
public IQueryable<tblComplaintRecommendation> GettblComplaintRecommendations(Expression<Func<tblComplaintRecommendation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintRecommendationRepository.GetMany(where);
}
public tblComplaintRecommendation GettblComplaintRecommendationById(int id)
{
 return _tblComplaintRecommendationRepository.GetById(id);
}
public void InserttblComplaintRecommendation(tblComplaintRecommendation objtblComplaintRecommendation)
{
_tblComplaintRecommendationRepository.Add(objtblComplaintRecommendation);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintRecommendation(IEnumerable<tblComplaintRecommendation> objtblComplaintRecommendation)
{
foreach (var item in objtblComplaintRecommendation)
{
 _tblComplaintRecommendationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintRecommendation(tblComplaintRecommendation objtblComplaintRecommendation)
{
   _tblComplaintRecommendationRepository.Update(objtblComplaintRecommendation);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintRecommendation(tblComplaintRecommendation objtblComplaintRecommendation)
{
    _tblComplaintRecommendationRepository.Delete(objtblComplaintRecommendation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintRecommendationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintRecommendationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintRecommendationRepository != null)
       {
           _tblComplaintRecommendationRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~tblComplaintRecommendationService()
 {
     Dispose();
 }
}
}
