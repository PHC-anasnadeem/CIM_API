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
public class tblComplaint_finalDecisionService : ItblComplaint_finalDecisionService
{
private readonly ItblComplaint_finalDecisionRepository _tblComplaint_finalDecisionRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_finalDecisionService(ItblComplaint_finalDecisionRepository objtblComplaint_finalDecisionRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_finalDecisionRepository = objtblComplaint_finalDecisionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_finalDecisionService Members
public IEnumerable<tblComplaint_finalDecision> GettblComplaint_finalDecisions()
{
 return _tblComplaint_finalDecisionRepository.GetAll();
}
public IQueryable<tblComplaint_finalDecision> GettblComplaint_finalDecisions(Expression<Func<tblComplaint_finalDecision, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_finalDecisionRepository.GetMany(where);
}
public tblComplaint_finalDecision GettblComplaint_finalDecisionById(int id)
{
 return _tblComplaint_finalDecisionRepository.GetById(id);
}
public void InserttblComplaint_finalDecision(tblComplaint_finalDecision objtblComplaint_finalDecision)
{
_tblComplaint_finalDecisionRepository.Add(objtblComplaint_finalDecision);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_finalDecision(IEnumerable<tblComplaint_finalDecision> objtblComplaint_finalDecision)
{
foreach (var item in objtblComplaint_finalDecision)
{
 _tblComplaint_finalDecisionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_finalDecision(tblComplaint_finalDecision objtblComplaint_finalDecision)
{
   _tblComplaint_finalDecisionRepository.Update(objtblComplaint_finalDecision);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_finalDecision(tblComplaint_finalDecision objtblComplaint_finalDecision)
{
    _tblComplaint_finalDecisionRepository.Delete(objtblComplaint_finalDecision);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_finalDecisionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_finalDecisionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_finalDecisionRepository != null)
       {
           _tblComplaint_finalDecisionRepository.Dispose();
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
 ~tblComplaint_finalDecisionService()
 {
     Dispose();
 }
}
}
