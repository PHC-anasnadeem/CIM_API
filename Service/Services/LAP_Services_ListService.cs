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
public class LAP_Services_ListService : ILAP_Services_ListService
{
private readonly ILAP_Services_ListRepository _LAP_Services_ListRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_Services_ListService(ILAP_Services_ListRepository objLAP_Services_ListRepository, IUnitofWork unitOfWork)
{
 _LAP_Services_ListRepository = objLAP_Services_ListRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_Services_ListService Members
public IEnumerable<LAP_Services_List> GetLAP_Services_Lists()
{
 return _LAP_Services_ListRepository.GetAll();
}
public IQueryable<LAP_Services_List> GetLAP_Services_Lists(Expression<Func<LAP_Services_List, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_Services_ListRepository.GetMany(where);
}
public LAP_Services_List GetLAP_Services_ListById(int id)
{
 return _LAP_Services_ListRepository.GetById(id);
}
public void InsertLAP_Services_List(LAP_Services_List objLAP_Services_List)
{
_LAP_Services_ListRepository.Add(objLAP_Services_List);
_unitOfWork.Commit();
}
public void InsertBulkLAP_Services_List(IEnumerable<LAP_Services_List> objLAP_Services_List)
{
foreach (var item in objLAP_Services_List)
{
 _LAP_Services_ListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_Services_List(LAP_Services_List objLAP_Services_List)
{
   _LAP_Services_ListRepository.Update(objLAP_Services_List);
   _unitOfWork.Commit();
 }
public void DeleteLAP_Services_List(LAP_Services_List objLAP_Services_List)
{
    _LAP_Services_ListRepository.Delete(objLAP_Services_List);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_Services_ListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_Services_ListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_Services_ListRepository != null)
       {
           _LAP_Services_ListRepository.Dispose();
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
 ~LAP_Services_ListService()
 {
     Dispose();
 }
}
}
