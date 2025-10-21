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
public class tblAQCFeedBackActionLookUpService : ItblAQCFeedBackActionLookUpService
{
private readonly ItblAQCFeedBackActionLookUpRepository _tblAQCFeedBackActionLookUpRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCFeedBackActionLookUpService(ItblAQCFeedBackActionLookUpRepository objtblAQCFeedBackActionLookUpRepository, IUnitofWork unitOfWork)
{
 _tblAQCFeedBackActionLookUpRepository = objtblAQCFeedBackActionLookUpRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCFeedBackActionLookUpService Members
public IEnumerable<tblAQCFeedBackActionLookUp> GettblAQCFeedBackActionLookUps()
{
 return _tblAQCFeedBackActionLookUpRepository.GetAll();
}
public IQueryable<tblAQCFeedBackActionLookUp> GettblAQCFeedBackActionLookUps(Expression<Func<tblAQCFeedBackActionLookUp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCFeedBackActionLookUpRepository.GetMany(where);
}
public tblAQCFeedBackActionLookUp GettblAQCFeedBackActionLookUpById(int id)
{
 return _tblAQCFeedBackActionLookUpRepository.GetById(id);
}
public void InserttblAQCFeedBackActionLookUp(tblAQCFeedBackActionLookUp objtblAQCFeedBackActionLookUp)
{
_tblAQCFeedBackActionLookUpRepository.Add(objtblAQCFeedBackActionLookUp);
_unitOfWork.Commit();
}
public void InsertBulktblAQCFeedBackActionLookUp(IEnumerable<tblAQCFeedBackActionLookUp> objtblAQCFeedBackActionLookUp)
{
foreach (var item in objtblAQCFeedBackActionLookUp)
{
 _tblAQCFeedBackActionLookUpRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCFeedBackActionLookUp(tblAQCFeedBackActionLookUp objtblAQCFeedBackActionLookUp)
{
   _tblAQCFeedBackActionLookUpRepository.Update(objtblAQCFeedBackActionLookUp);
   _unitOfWork.Commit();
 }
public void DeletetblAQCFeedBackActionLookUp(tblAQCFeedBackActionLookUp objtblAQCFeedBackActionLookUp)
{
    _tblAQCFeedBackActionLookUpRepository.Delete(objtblAQCFeedBackActionLookUp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCFeedBackActionLookUpRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCFeedBackActionLookUpRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCFeedBackActionLookUpRepository != null)
       {
           _tblAQCFeedBackActionLookUpRepository.Dispose();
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
 ~tblAQCFeedBackActionLookUpService()
 {
     Dispose();
 }
}
}
