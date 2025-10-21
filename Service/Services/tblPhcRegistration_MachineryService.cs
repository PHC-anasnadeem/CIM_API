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
public class tblPhcRegistration_MachineryService : ItblPhcRegistration_MachineryService
{
private readonly ItblPhcRegistration_MachineryRepository _tblPhcRegistration_MachineryRepository;
private readonly IUnitofWork _unitOfWork;
public tblPhcRegistration_MachineryService(ItblPhcRegistration_MachineryRepository objtblPhcRegistration_MachineryRepository, IUnitofWork unitOfWork)
{
 _tblPhcRegistration_MachineryRepository = objtblPhcRegistration_MachineryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPhcRegistration_MachineryService Members
public IEnumerable<tblPhcRegistration_Machinery> GettblPhcRegistration_Machinerys()
{
 return _tblPhcRegistration_MachineryRepository.GetAll();
}
public IQueryable<tblPhcRegistration_Machinery> GettblPhcRegistration_Machinerys(Expression<Func<tblPhcRegistration_Machinery, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPhcRegistration_MachineryRepository.GetMany(where);
}
public tblPhcRegistration_Machinery GettblPhcRegistration_MachineryById(int id)
{
 return _tblPhcRegistration_MachineryRepository.GetById(id);
}
public void InserttblPhcRegistration_Machinery(tblPhcRegistration_Machinery objtblPhcRegistration_Machinery)
{
_tblPhcRegistration_MachineryRepository.Add(objtblPhcRegistration_Machinery);
_unitOfWork.Commit();
}
public void InsertBulktblPhcRegistration_Machinery(IEnumerable<tblPhcRegistration_Machinery> objtblPhcRegistration_Machinery)
{
foreach (var item in objtblPhcRegistration_Machinery)
{
 _tblPhcRegistration_MachineryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPhcRegistration_Machinery(tblPhcRegistration_Machinery objtblPhcRegistration_Machinery)
{
   _tblPhcRegistration_MachineryRepository.Update(objtblPhcRegistration_Machinery);
   _unitOfWork.Commit();
 }
public void DeletetblPhcRegistration_Machinery(tblPhcRegistration_Machinery objtblPhcRegistration_Machinery)
{
    _tblPhcRegistration_MachineryRepository.Delete(objtblPhcRegistration_Machinery);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPhcRegistration_MachineryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPhcRegistration_MachineryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPhcRegistration_MachineryRepository != null)
       {
           _tblPhcRegistration_MachineryRepository.Dispose();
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
 ~tblPhcRegistration_MachineryService()
 {
     Dispose();
 }
}
}
