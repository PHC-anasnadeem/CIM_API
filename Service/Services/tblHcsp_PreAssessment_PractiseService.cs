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
public class tblHcsp_PreAssessment_PractiseService : ItblHcsp_PreAssessment_PractiseService
{
private readonly ItblHcsp_PreAssessment_PractiseRepository _tblHcsp_PreAssessment_PractiseRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_PreAssessment_PractiseService(ItblHcsp_PreAssessment_PractiseRepository objtblHcsp_PreAssessment_PractiseRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_PreAssessment_PractiseRepository = objtblHcsp_PreAssessment_PractiseRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_PreAssessment_PractiseService Members
public IEnumerable<tblHcsp_PreAssessment_Practise> GettblHcsp_PreAssessment_Practises()
{
 return _tblHcsp_PreAssessment_PractiseRepository.GetAll();
}
public IQueryable<tblHcsp_PreAssessment_Practise> GettblHcsp_PreAssessment_Practises(Expression<Func<tblHcsp_PreAssessment_Practise, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_PreAssessment_PractiseRepository.GetMany(where);
}
public tblHcsp_PreAssessment_Practise GettblHcsp_PreAssessment_PractiseById(int id)
{
 return _tblHcsp_PreAssessment_PractiseRepository.GetById(id);
}
public void InserttblHcsp_PreAssessment_Practise(tblHcsp_PreAssessment_Practise objtblHcsp_PreAssessment_Practise)
{
_tblHcsp_PreAssessment_PractiseRepository.Add(objtblHcsp_PreAssessment_Practise);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_PreAssessment_Practise(IEnumerable<tblHcsp_PreAssessment_Practise> objtblHcsp_PreAssessment_Practise)
{
foreach (var item in objtblHcsp_PreAssessment_Practise)
{
 _tblHcsp_PreAssessment_PractiseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_PreAssessment_Practise(tblHcsp_PreAssessment_Practise objtblHcsp_PreAssessment_Practise)
{
   _tblHcsp_PreAssessment_PractiseRepository.Update(objtblHcsp_PreAssessment_Practise);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_PreAssessment_Practise(tblHcsp_PreAssessment_Practise objtblHcsp_PreAssessment_Practise)
{
    _tblHcsp_PreAssessment_PractiseRepository.Delete(objtblHcsp_PreAssessment_Practise);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_PreAssessment_PractiseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_PreAssessment_PractiseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_PreAssessment_PractiseRepository != null)
       {
           _tblHcsp_PreAssessment_PractiseRepository.Dispose();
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
 ~tblHcsp_PreAssessment_PractiseService()
 {
     Dispose();
 }
}
}
