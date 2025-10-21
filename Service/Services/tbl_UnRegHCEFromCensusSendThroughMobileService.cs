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
public class tbl_UnRegHCEFromCensusSendThroughMobileService : Itbl_UnRegHCEFromCensusSendThroughMobileService
{
private readonly Itbl_UnRegHCEFromCensusSendThroughMobileRepository _tbl_UnRegHCEFromCensusSendThroughMobileRepository;
private readonly IUnitofWork _unitOfWork;
public tbl_UnRegHCEFromCensusSendThroughMobileService(Itbl_UnRegHCEFromCensusSendThroughMobileRepository objtbl_UnRegHCEFromCensusSendThroughMobileRepository, IUnitofWork unitOfWork)
{
 _tbl_UnRegHCEFromCensusSendThroughMobileRepository = objtbl_UnRegHCEFromCensusSendThroughMobileRepository;
 _unitOfWork = unitOfWork;
}
#region Itbl_UnRegHCEFromCensusSendThroughMobileService Members
public IEnumerable<tbl_UnRegHCEFromCensusSendThroughMobile> Gettbl_UnRegHCEFromCensusSendThroughMobiles()
{
 return _tbl_UnRegHCEFromCensusSendThroughMobileRepository.GetAll();
}
public IQueryable<tbl_UnRegHCEFromCensusSendThroughMobile> Gettbl_UnRegHCEFromCensusSendThroughMobiles(Expression<Func<tbl_UnRegHCEFromCensusSendThroughMobile, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbl_UnRegHCEFromCensusSendThroughMobileRepository.GetMany(where);
}
public tbl_UnRegHCEFromCensusSendThroughMobile Gettbl_UnRegHCEFromCensusSendThroughMobileById(int id)
{
 return _tbl_UnRegHCEFromCensusSendThroughMobileRepository.GetById(id);
}
public void Inserttbl_UnRegHCEFromCensusSendThroughMobile(tbl_UnRegHCEFromCensusSendThroughMobile objtbl_UnRegHCEFromCensusSendThroughMobile)
{
_tbl_UnRegHCEFromCensusSendThroughMobileRepository.Add(objtbl_UnRegHCEFromCensusSendThroughMobile);
_unitOfWork.Commit();
}
public void InsertBulktbl_UnRegHCEFromCensusSendThroughMobile(IEnumerable<tbl_UnRegHCEFromCensusSendThroughMobile> objtbl_UnRegHCEFromCensusSendThroughMobile)
{
foreach (var item in objtbl_UnRegHCEFromCensusSendThroughMobile)
{
 _tbl_UnRegHCEFromCensusSendThroughMobileRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetbl_UnRegHCEFromCensusSendThroughMobile(tbl_UnRegHCEFromCensusSendThroughMobile objtbl_UnRegHCEFromCensusSendThroughMobile)
{
   _tbl_UnRegHCEFromCensusSendThroughMobileRepository.Update(objtbl_UnRegHCEFromCensusSendThroughMobile);
   _unitOfWork.Commit();
 }
public void Deletetbl_UnRegHCEFromCensusSendThroughMobile(tbl_UnRegHCEFromCensusSendThroughMobile objtbl_UnRegHCEFromCensusSendThroughMobile)
{
    _tbl_UnRegHCEFromCensusSendThroughMobileRepository.Delete(objtbl_UnRegHCEFromCensusSendThroughMobile);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbl_UnRegHCEFromCensusSendThroughMobileRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbl_UnRegHCEFromCensusSendThroughMobileRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbl_UnRegHCEFromCensusSendThroughMobileRepository != null)
       {
           _tbl_UnRegHCEFromCensusSendThroughMobileRepository.Dispose();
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
 ~tbl_UnRegHCEFromCensusSendThroughMobileService()
 {
     Dispose();
 }
}
}
