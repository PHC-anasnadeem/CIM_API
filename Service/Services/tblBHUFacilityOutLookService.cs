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
public class tblBHUFacilityOutLookService : ItblBHUFacilityOutLookService
{
private readonly ItblBHUFacilityOutLookRepository _tblBHUFacilityOutLookRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUFacilityOutLookService(ItblBHUFacilityOutLookRepository objtblBHUFacilityOutLookRepository, IUnitofWork unitOfWork)
{
 _tblBHUFacilityOutLookRepository = objtblBHUFacilityOutLookRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUFacilityOutLookService Members
public IEnumerable<tblBHUFacilityOutLook> GettblBHUFacilityOutLooks()
{
 return _tblBHUFacilityOutLookRepository.GetAll();
}
public IQueryable<tblBHUFacilityOutLook> GettblBHUFacilityOutLooks(Expression<Func<tblBHUFacilityOutLook, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUFacilityOutLookRepository.GetMany(where);
}
public tblBHUFacilityOutLook GettblBHUFacilityOutLookById(int id)
{
 return _tblBHUFacilityOutLookRepository.GetById(id);
}
public void InserttblBHUFacilityOutLook(tblBHUFacilityOutLook objtblBHUFacilityOutLook)
{
_tblBHUFacilityOutLookRepository.Add(objtblBHUFacilityOutLook);
_unitOfWork.Commit();
}
public void InsertBulktblBHUFacilityOutLook(IEnumerable<tblBHUFacilityOutLook> objtblBHUFacilityOutLook)
{
foreach (var item in objtblBHUFacilityOutLook)
{
 _tblBHUFacilityOutLookRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUFacilityOutLook(tblBHUFacilityOutLook objtblBHUFacilityOutLook)
{
   _tblBHUFacilityOutLookRepository.Update(objtblBHUFacilityOutLook);
   _unitOfWork.Commit();
 }
public void DeletetblBHUFacilityOutLook(tblBHUFacilityOutLook objtblBHUFacilityOutLook)
{
    _tblBHUFacilityOutLookRepository.Delete(objtblBHUFacilityOutLook);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUFacilityOutLookRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUFacilityOutLookRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUFacilityOutLookRepository != null)
       {
           _tblBHUFacilityOutLookRepository.Dispose();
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
 ~tblBHUFacilityOutLookService()
 {
     Dispose();
 }
}
}
