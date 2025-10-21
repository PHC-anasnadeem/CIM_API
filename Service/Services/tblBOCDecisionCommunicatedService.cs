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
public class tblBOCDecisionCommunicatedService : ItblBOCDecisionCommunicatedService
{
private readonly ItblBOCDecisionCommunicatedRepository _tblBOCDecisionCommunicatedRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionCommunicatedService(ItblBOCDecisionCommunicatedRepository objtblBOCDecisionCommunicatedRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionCommunicatedRepository = objtblBOCDecisionCommunicatedRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionCommunicatedService Members
public IEnumerable<tblBOCDecisionCommunicated> GettblBOCDecisionCommunicateds()
{
 return _tblBOCDecisionCommunicatedRepository.GetAll();
}
public IQueryable<tblBOCDecisionCommunicated> GettblBOCDecisionCommunicateds(Expression<Func<tblBOCDecisionCommunicated, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionCommunicatedRepository.GetMany(where);
}
public tblBOCDecisionCommunicated GettblBOCDecisionCommunicatedById(int id)
{
 return _tblBOCDecisionCommunicatedRepository.GetById(id);
}
public void InserttblBOCDecisionCommunicated(tblBOCDecisionCommunicated objtblBOCDecisionCommunicated)
{
_tblBOCDecisionCommunicatedRepository.Add(objtblBOCDecisionCommunicated);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionCommunicated(IEnumerable<tblBOCDecisionCommunicated> objtblBOCDecisionCommunicated)
{
foreach (var item in objtblBOCDecisionCommunicated)
{
 _tblBOCDecisionCommunicatedRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionCommunicated(tblBOCDecisionCommunicated objtblBOCDecisionCommunicated)
{
   _tblBOCDecisionCommunicatedRepository.Update(objtblBOCDecisionCommunicated);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionCommunicated(tblBOCDecisionCommunicated objtblBOCDecisionCommunicated)
{
    _tblBOCDecisionCommunicatedRepository.Delete(objtblBOCDecisionCommunicated);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionCommunicatedRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionCommunicatedRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionCommunicatedRepository != null)
       {
           _tblBOCDecisionCommunicatedRepository.Dispose();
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
 ~tblBOCDecisionCommunicatedService()
 {
     Dispose();
 }
}
}
