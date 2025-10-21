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
public class vw_GetAllComplaints_BocDecisionService : Ivw_GetAllComplaints_BocDecisionService
{
private readonly Ivw_GetAllComplaints_BocDecisionRepository _vw_GetAllComplaints_BocDecisionRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllComplaints_BocDecisionService(Ivw_GetAllComplaints_BocDecisionRepository objvw_GetAllComplaints_BocDecisionRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllComplaints_BocDecisionRepository = objvw_GetAllComplaints_BocDecisionRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllComplaints_BocDecisionService Members
public IEnumerable<vw_GetAllComplaints_BocDecision> Getvw_GetAllComplaints_BocDecisions()
{
 return _vw_GetAllComplaints_BocDecisionRepository.GetAll();
}
public IQueryable<vw_GetAllComplaints_BocDecision> Getvw_GetAllComplaints_BocDecisions(Expression<Func<vw_GetAllComplaints_BocDecision, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllComplaints_BocDecisionRepository.GetMany(where);
}
public vw_GetAllComplaints_BocDecision Getvw_GetAllComplaints_BocDecisionById(int id)
{
 return _vw_GetAllComplaints_BocDecisionRepository.GetById(id);
}
public void Insertvw_GetAllComplaints_BocDecision(vw_GetAllComplaints_BocDecision objvw_GetAllComplaints_BocDecision)
{
_vw_GetAllComplaints_BocDecisionRepository.Add(objvw_GetAllComplaints_BocDecision);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllComplaints_BocDecision(IEnumerable<vw_GetAllComplaints_BocDecision> objvw_GetAllComplaints_BocDecision)
{
foreach (var item in objvw_GetAllComplaints_BocDecision)
{
 _vw_GetAllComplaints_BocDecisionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllComplaints_BocDecision(vw_GetAllComplaints_BocDecision objvw_GetAllComplaints_BocDecision)
{
   _vw_GetAllComplaints_BocDecisionRepository.Update(objvw_GetAllComplaints_BocDecision);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllComplaints_BocDecision(vw_GetAllComplaints_BocDecision objvw_GetAllComplaints_BocDecision)
{
    _vw_GetAllComplaints_BocDecisionRepository.Delete(objvw_GetAllComplaints_BocDecision);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllComplaints_BocDecisionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllComplaints_BocDecisionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllComplaints_BocDecisionRepository != null)
       {
           _vw_GetAllComplaints_BocDecisionRepository.Dispose();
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
 ~vw_GetAllComplaints_BocDecisionService()
 {
     Dispose();
 }
}
}
