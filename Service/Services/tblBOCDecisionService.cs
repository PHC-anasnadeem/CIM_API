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
public class tblBOCDecisionService : ItblBOCDecisionService
{
private readonly ItblBOCDecisionRepository _tblBOCDecisionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionService(ItblBOCDecisionRepository objtblBOCDecisionRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionRepository = objtblBOCDecisionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionService Members
public IEnumerable<tblBOCDecision> GettblBOCDecisions()
{
 return _tblBOCDecisionRepository.GetAll();
}
public IQueryable<tblBOCDecision> GettblBOCDecisions(Expression<Func<tblBOCDecision, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionRepository.GetMany(where);
}
public tblBOCDecision GettblBOCDecisionById(int id)
{
 return _tblBOCDecisionRepository.GetById(id);
}
public void InserttblBOCDecision(tblBOCDecision objtblBOCDecision)
{
_tblBOCDecisionRepository.Add(objtblBOCDecision);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecision(IEnumerable<tblBOCDecision> objtblBOCDecision)
{
foreach (var item in objtblBOCDecision)
{
 _tblBOCDecisionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecision(tblBOCDecision objtblBOCDecision)
{
   _tblBOCDecisionRepository.Update(objtblBOCDecision);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecision(tblBOCDecision objtblBOCDecision)
{
    _tblBOCDecisionRepository.Delete(objtblBOCDecision);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionRepository != null)
       {
           _tblBOCDecisionRepository.Dispose();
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
 ~tblBOCDecisionService()
 {
     Dispose();
 }
}
}
