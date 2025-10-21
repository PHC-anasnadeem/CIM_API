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
public class tblRegistration_ServicesProvidedDetailService : ItblRegistration_ServicesProvidedDetailService
{
private readonly ItblRegistration_ServicesProvidedDetailRepository _tblRegistration_ServicesProvidedDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblRegistration_ServicesProvidedDetailService(ItblRegistration_ServicesProvidedDetailRepository objtblRegistration_ServicesProvidedDetailRepository, IUnitofWork unitOfWork)
{
 _tblRegistration_ServicesProvidedDetailRepository = objtblRegistration_ServicesProvidedDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblRegistration_ServicesProvidedDetailService Members
public IEnumerable<tblRegistration_ServicesProvidedDetail> GettblRegistration_ServicesProvidedDetails()
{
 return _tblRegistration_ServicesProvidedDetailRepository.GetAll();
}
public IQueryable<tblRegistration_ServicesProvidedDetail> GettblRegistration_ServicesProvidedDetails(Expression<Func<tblRegistration_ServicesProvidedDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblRegistration_ServicesProvidedDetailRepository.GetMany(where);
}
public tblRegistration_ServicesProvidedDetail GettblRegistration_ServicesProvidedDetailById(int id)
{
 return _tblRegistration_ServicesProvidedDetailRepository.GetById(id);
}
public void InserttblRegistration_ServicesProvidedDetail(tblRegistration_ServicesProvidedDetail objtblRegistration_ServicesProvidedDetail)
{
_tblRegistration_ServicesProvidedDetailRepository.Add(objtblRegistration_ServicesProvidedDetail);
_unitOfWork.Commit();
}
public void InsertBulktblRegistration_ServicesProvidedDetail(IEnumerable<tblRegistration_ServicesProvidedDetail> objtblRegistration_ServicesProvidedDetail)
{
foreach (var item in objtblRegistration_ServicesProvidedDetail)
{
 _tblRegistration_ServicesProvidedDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblRegistration_ServicesProvidedDetail(tblRegistration_ServicesProvidedDetail objtblRegistration_ServicesProvidedDetail)
{
   _tblRegistration_ServicesProvidedDetailRepository.Update(objtblRegistration_ServicesProvidedDetail);
   _unitOfWork.Commit();
 }
public void DeletetblRegistration_ServicesProvidedDetail(tblRegistration_ServicesProvidedDetail objtblRegistration_ServicesProvidedDetail)
{
    _tblRegistration_ServicesProvidedDetailRepository.Delete(objtblRegistration_ServicesProvidedDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblRegistration_ServicesProvidedDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblRegistration_ServicesProvidedDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblRegistration_ServicesProvidedDetailRepository != null)
       {
           _tblRegistration_ServicesProvidedDetailRepository.Dispose();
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
 ~tblRegistration_ServicesProvidedDetailService()
 {
     Dispose();
 }
}
}
