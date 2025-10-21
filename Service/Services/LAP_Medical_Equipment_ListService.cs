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
public class LAP_Medical_Equipment_ListService : ILAP_Medical_Equipment_ListService
{
private readonly ILAP_Medical_Equipment_ListRepository _LAP_Medical_Equipment_ListRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_Medical_Equipment_ListService(ILAP_Medical_Equipment_ListRepository objLAP_Medical_Equipment_ListRepository, IUnitofWork unitOfWork)
{
 _LAP_Medical_Equipment_ListRepository = objLAP_Medical_Equipment_ListRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_Medical_Equipment_ListService Members
public IEnumerable<LAP_Medical_Equipment_List> GetLAP_Medical_Equipment_Lists()
{
 return _LAP_Medical_Equipment_ListRepository.GetAll();
}
public IQueryable<LAP_Medical_Equipment_List> GetLAP_Medical_Equipment_Lists(Expression<Func<LAP_Medical_Equipment_List, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_Medical_Equipment_ListRepository.GetMany(where);
}
public LAP_Medical_Equipment_List GetLAP_Medical_Equipment_ListById(int id)
{
 return _LAP_Medical_Equipment_ListRepository.GetById(id);
}
public void InsertLAP_Medical_Equipment_List(LAP_Medical_Equipment_List objLAP_Medical_Equipment_List)
{
_LAP_Medical_Equipment_ListRepository.Add(objLAP_Medical_Equipment_List);
_unitOfWork.Commit();
}
public void InsertBulkLAP_Medical_Equipment_List(IEnumerable<LAP_Medical_Equipment_List> objLAP_Medical_Equipment_List)
{
foreach (var item in objLAP_Medical_Equipment_List)
{
 _LAP_Medical_Equipment_ListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_Medical_Equipment_List(LAP_Medical_Equipment_List objLAP_Medical_Equipment_List)
{
   _LAP_Medical_Equipment_ListRepository.Update(objLAP_Medical_Equipment_List);
   _unitOfWork.Commit();
 }
public void DeleteLAP_Medical_Equipment_List(LAP_Medical_Equipment_List objLAP_Medical_Equipment_List)
{
    _LAP_Medical_Equipment_ListRepository.Delete(objLAP_Medical_Equipment_List);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_Medical_Equipment_ListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_Medical_Equipment_ListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_Medical_Equipment_ListRepository != null)
       {
           _LAP_Medical_Equipment_ListRepository.Dispose();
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
 ~LAP_Medical_Equipment_ListService()
 {
     Dispose();
 }
}
}
