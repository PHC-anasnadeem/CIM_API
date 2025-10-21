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
public class tblTHQ_DHQInfo_FacilityOutLookService : ItblTHQ_DHQInfo_FacilityOutLookService
{
private readonly ItblTHQ_DHQInfo_FacilityOutLookRepository _tblTHQ_DHQInfo_FacilityOutLookRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQInfo_FacilityOutLookService(ItblTHQ_DHQInfo_FacilityOutLookRepository objtblTHQ_DHQInfo_FacilityOutLookRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQInfo_FacilityOutLookRepository = objtblTHQ_DHQInfo_FacilityOutLookRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQInfo_FacilityOutLookService Members
public IEnumerable<tblTHQ_DHQInfo_FacilityOutLook> GettblTHQ_DHQInfo_FacilityOutLooks()
{
 return _tblTHQ_DHQInfo_FacilityOutLookRepository.GetAll();
}
public IQueryable<tblTHQ_DHQInfo_FacilityOutLook> GettblTHQ_DHQInfo_FacilityOutLooks(Expression<Func<tblTHQ_DHQInfo_FacilityOutLook, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQInfo_FacilityOutLookRepository.GetMany(where);
}
public tblTHQ_DHQInfo_FacilityOutLook GettblTHQ_DHQInfo_FacilityOutLookById(int id)
{
 return _tblTHQ_DHQInfo_FacilityOutLookRepository.GetById(id);
}
public void InserttblTHQ_DHQInfo_FacilityOutLook(tblTHQ_DHQInfo_FacilityOutLook objtblTHQ_DHQInfo_FacilityOutLook)
{
_tblTHQ_DHQInfo_FacilityOutLookRepository.Add(objtblTHQ_DHQInfo_FacilityOutLook);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQInfo_FacilityOutLook(IEnumerable<tblTHQ_DHQInfo_FacilityOutLook> objtblTHQ_DHQInfo_FacilityOutLook)
{
foreach (var item in objtblTHQ_DHQInfo_FacilityOutLook)
{
 _tblTHQ_DHQInfo_FacilityOutLookRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQInfo_FacilityOutLook(tblTHQ_DHQInfo_FacilityOutLook objtblTHQ_DHQInfo_FacilityOutLook)
{
   _tblTHQ_DHQInfo_FacilityOutLookRepository.Update(objtblTHQ_DHQInfo_FacilityOutLook);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQInfo_FacilityOutLook(tblTHQ_DHQInfo_FacilityOutLook objtblTHQ_DHQInfo_FacilityOutLook)
{
    _tblTHQ_DHQInfo_FacilityOutLookRepository.Delete(objtblTHQ_DHQInfo_FacilityOutLook);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQInfo_FacilityOutLookRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQInfo_FacilityOutLookRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQInfo_FacilityOutLookRepository != null)
       {
           _tblTHQ_DHQInfo_FacilityOutLookRepository.Dispose();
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
 ~tblTHQ_DHQInfo_FacilityOutLookService()
 {
     Dispose();
 }
}
}
