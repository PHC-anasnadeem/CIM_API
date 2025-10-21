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
public class tblHCSPTrainedCountForCOOService : ItblHCSPTrainedCountForCOOService
{
private readonly ItblHCSPTrainedCountForCOORepository _tblHCSPTrainedCountForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSPTrainedCountForCOOService(ItblHCSPTrainedCountForCOORepository objtblHCSPTrainedCountForCOORepository, IUnitofWork unitOfWork)
{
 _tblHCSPTrainedCountForCOORepository = objtblHCSPTrainedCountForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSPTrainedCountForCOOService Members
public IEnumerable<tblHCSPTrainedCountForCOO> GettblHCSPTrainedCountForCOOs()
{
 return _tblHCSPTrainedCountForCOORepository.GetAll();
}
public IQueryable<tblHCSPTrainedCountForCOO> GettblHCSPTrainedCountForCOOs(Expression<Func<tblHCSPTrainedCountForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSPTrainedCountForCOORepository.GetMany(where);
}
public tblHCSPTrainedCountForCOO GettblHCSPTrainedCountForCOOById(int id)
{
 return _tblHCSPTrainedCountForCOORepository.GetById(id);
}
public void InserttblHCSPTrainedCountForCOO(tblHCSPTrainedCountForCOO objtblHCSPTrainedCountForCOO)
{
_tblHCSPTrainedCountForCOORepository.Add(objtblHCSPTrainedCountForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblHCSPTrainedCountForCOO(IEnumerable<tblHCSPTrainedCountForCOO> objtblHCSPTrainedCountForCOO)
{
foreach (var item in objtblHCSPTrainedCountForCOO)
{
 _tblHCSPTrainedCountForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSPTrainedCountForCOO(tblHCSPTrainedCountForCOO objtblHCSPTrainedCountForCOO)
{
   _tblHCSPTrainedCountForCOORepository.Update(objtblHCSPTrainedCountForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblHCSPTrainedCountForCOO(tblHCSPTrainedCountForCOO objtblHCSPTrainedCountForCOO)
{
    _tblHCSPTrainedCountForCOORepository.Delete(objtblHCSPTrainedCountForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSPTrainedCountForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSPTrainedCountForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSPTrainedCountForCOORepository != null)
       {
           _tblHCSPTrainedCountForCOORepository.Dispose();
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
 ~tblHCSPTrainedCountForCOOService()
 {
     Dispose();
 }
}
}
