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
public class tblHCE_BedCapacityService : ItblHCE_BedCapacityService
{
private readonly ItblHCE_BedCapacityRepository _tblHCE_BedCapacityRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_BedCapacityService(ItblHCE_BedCapacityRepository objtblHCE_BedCapacityRepository, IUnitofWork unitOfWork)
{
 _tblHCE_BedCapacityRepository = objtblHCE_BedCapacityRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_BedCapacityService Members
public IEnumerable<tblHCE_BedCapacity> GettblHCE_BedCapacitys()
{
 return _tblHCE_BedCapacityRepository.GetAll();
}
public IQueryable<tblHCE_BedCapacity> GettblHCE_BedCapacitys(Expression<Func<tblHCE_BedCapacity, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_BedCapacityRepository.GetMany(where);
}
public tblHCE_BedCapacity GettblHCE_BedCapacityById(int id)
{
 return _tblHCE_BedCapacityRepository.GetById(id);
}
public void InserttblHCE_BedCapacity(tblHCE_BedCapacity objtblHCE_BedCapacity)
{
_tblHCE_BedCapacityRepository.Add(objtblHCE_BedCapacity);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_BedCapacity(IEnumerable<tblHCE_BedCapacity> objtblHCE_BedCapacity)
{
foreach (var item in objtblHCE_BedCapacity)
{
 _tblHCE_BedCapacityRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_BedCapacity(tblHCE_BedCapacity objtblHCE_BedCapacity)
{
   _tblHCE_BedCapacityRepository.Update(objtblHCE_BedCapacity);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_BedCapacity(tblHCE_BedCapacity objtblHCE_BedCapacity)
{
    _tblHCE_BedCapacityRepository.Delete(objtblHCE_BedCapacity);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_BedCapacityRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_BedCapacityRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_BedCapacityRepository != null)
       {
           _tblHCE_BedCapacityRepository.Dispose();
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
 ~tblHCE_BedCapacityService()
 {
     Dispose();
 }
}
}
