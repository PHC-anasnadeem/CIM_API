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
public class tblTHQ_DHQFacilityOutLookService : ItblTHQ_DHQFacilityOutLookService
{
private readonly ItblTHQ_DHQFacilityOutLookRepository _tblTHQ_DHQFacilityOutLookRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQFacilityOutLookService(ItblTHQ_DHQFacilityOutLookRepository objtblTHQ_DHQFacilityOutLookRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQFacilityOutLookRepository = objtblTHQ_DHQFacilityOutLookRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQFacilityOutLookService Members
public IEnumerable<tblTHQ_DHQFacilityOutLook> GettblTHQ_DHQFacilityOutLooks()
{
 return _tblTHQ_DHQFacilityOutLookRepository.GetAll();
}
public IQueryable<tblTHQ_DHQFacilityOutLook> GettblTHQ_DHQFacilityOutLooks(Expression<Func<tblTHQ_DHQFacilityOutLook, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQFacilityOutLookRepository.GetMany(where);
}
public tblTHQ_DHQFacilityOutLook GettblTHQ_DHQFacilityOutLookById(int id)
{
 return _tblTHQ_DHQFacilityOutLookRepository.GetById(id);
}
public void InserttblTHQ_DHQFacilityOutLook(tblTHQ_DHQFacilityOutLook objtblTHQ_DHQFacilityOutLook)
{
_tblTHQ_DHQFacilityOutLookRepository.Add(objtblTHQ_DHQFacilityOutLook);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQFacilityOutLook(IEnumerable<tblTHQ_DHQFacilityOutLook> objtblTHQ_DHQFacilityOutLook)
{
foreach (var item in objtblTHQ_DHQFacilityOutLook)
{
 _tblTHQ_DHQFacilityOutLookRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQFacilityOutLook(tblTHQ_DHQFacilityOutLook objtblTHQ_DHQFacilityOutLook)
{
   _tblTHQ_DHQFacilityOutLookRepository.Update(objtblTHQ_DHQFacilityOutLook);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQFacilityOutLook(tblTHQ_DHQFacilityOutLook objtblTHQ_DHQFacilityOutLook)
{
    _tblTHQ_DHQFacilityOutLookRepository.Delete(objtblTHQ_DHQFacilityOutLook);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQFacilityOutLookRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQFacilityOutLookRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQFacilityOutLookRepository != null)
       {
           _tblTHQ_DHQFacilityOutLookRepository.Dispose();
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
 ~tblTHQ_DHQFacilityOutLookService()
 {
     Dispose();
 }
}
}
