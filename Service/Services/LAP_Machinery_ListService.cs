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
public class LAP_Machinery_ListService : ILAP_Machinery_ListService
{
private readonly ILAP_Machinery_ListRepository _LAP_Machinery_ListRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_Machinery_ListService(ILAP_Machinery_ListRepository objLAP_Machinery_ListRepository, IUnitofWork unitOfWork)
{
 _LAP_Machinery_ListRepository = objLAP_Machinery_ListRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_Machinery_ListService Members
public IEnumerable<LAP_Machinery_List> GetLAP_Machinery_Lists()
{
 return _LAP_Machinery_ListRepository.GetAll();
}
public IQueryable<LAP_Machinery_List> GetLAP_Machinery_Lists(Expression<Func<LAP_Machinery_List, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_Machinery_ListRepository.GetMany(where);
}
public LAP_Machinery_List GetLAP_Machinery_ListById(int id)
{
 return _LAP_Machinery_ListRepository.GetById(id);
}
public void InsertLAP_Machinery_List(LAP_Machinery_List objLAP_Machinery_List)
{
_LAP_Machinery_ListRepository.Add(objLAP_Machinery_List);
_unitOfWork.Commit();
}
public void InsertBulkLAP_Machinery_List(IEnumerable<LAP_Machinery_List> objLAP_Machinery_List)
{
foreach (var item in objLAP_Machinery_List)
{
 _LAP_Machinery_ListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_Machinery_List(LAP_Machinery_List objLAP_Machinery_List)
{
   _LAP_Machinery_ListRepository.Update(objLAP_Machinery_List);
   _unitOfWork.Commit();
 }
public void DeleteLAP_Machinery_List(LAP_Machinery_List objLAP_Machinery_List)
{
    _LAP_Machinery_ListRepository.Delete(objLAP_Machinery_List);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_Machinery_ListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_Machinery_ListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_Machinery_ListRepository != null)
       {
           _LAP_Machinery_ListRepository.Dispose();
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
 ~LAP_Machinery_ListService()
 {
     Dispose();
 }
}
}
