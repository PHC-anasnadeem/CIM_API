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
public class tblBHUInfo_FacilityOutLookService : ItblBHUInfo_FacilityOutLookService
{
private readonly ItblBHUInfo_FacilityOutLookRepository _tblBHUInfo_FacilityOutLookRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUInfo_FacilityOutLookService(ItblBHUInfo_FacilityOutLookRepository objtblBHUInfo_FacilityOutLookRepository, IUnitofWork unitOfWork)
{
 _tblBHUInfo_FacilityOutLookRepository = objtblBHUInfo_FacilityOutLookRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUInfo_FacilityOutLookService Members
public IEnumerable<tblBHUInfo_FacilityOutLook> GettblBHUInfo_FacilityOutLooks()
{
 return _tblBHUInfo_FacilityOutLookRepository.GetAll();
}
public IQueryable<tblBHUInfo_FacilityOutLook> GettblBHUInfo_FacilityOutLooks(Expression<Func<tblBHUInfo_FacilityOutLook, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUInfo_FacilityOutLookRepository.GetMany(where);
}
public tblBHUInfo_FacilityOutLook GettblBHUInfo_FacilityOutLookById(int id)
{
 return _tblBHUInfo_FacilityOutLookRepository.GetById(id);
}
public void InserttblBHUInfo_FacilityOutLook(tblBHUInfo_FacilityOutLook objtblBHUInfo_FacilityOutLook)
{
_tblBHUInfo_FacilityOutLookRepository.Add(objtblBHUInfo_FacilityOutLook);
_unitOfWork.Commit();
}
public void InsertBulktblBHUInfo_FacilityOutLook(IEnumerable<tblBHUInfo_FacilityOutLook> objtblBHUInfo_FacilityOutLook)
{
foreach (var item in objtblBHUInfo_FacilityOutLook)
{
 _tblBHUInfo_FacilityOutLookRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUInfo_FacilityOutLook(tblBHUInfo_FacilityOutLook objtblBHUInfo_FacilityOutLook)
{
   _tblBHUInfo_FacilityOutLookRepository.Update(objtblBHUInfo_FacilityOutLook);
   _unitOfWork.Commit();
 }
public void DeletetblBHUInfo_FacilityOutLook(tblBHUInfo_FacilityOutLook objtblBHUInfo_FacilityOutLook)
{
    _tblBHUInfo_FacilityOutLookRepository.Delete(objtblBHUInfo_FacilityOutLook);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUInfo_FacilityOutLookRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUInfo_FacilityOutLookRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUInfo_FacilityOutLookRepository != null)
       {
           _tblBHUInfo_FacilityOutLookRepository.Dispose();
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
 ~tblBHUInfo_FacilityOutLookService()
 {
     Dispose();
 }
}
}
