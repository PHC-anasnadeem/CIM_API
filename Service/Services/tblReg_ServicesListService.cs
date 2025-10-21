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
public class tblReg_ServicesListService : ItblReg_ServicesListService
{
private readonly ItblReg_ServicesListRepository _tblReg_ServicesListRepository;
private readonly IUnitofWork _unitOfWork;
public tblReg_ServicesListService(ItblReg_ServicesListRepository objtblReg_ServicesListRepository, IUnitofWork unitOfWork)
{
 _tblReg_ServicesListRepository = objtblReg_ServicesListRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReg_ServicesListService Members
public IEnumerable<tblReg_ServicesList> GettblReg_ServicesLists()
{
 return _tblReg_ServicesListRepository.GetAll();
}
public IQueryable<tblReg_ServicesList> GettblReg_ServicesLists(Expression<Func<tblReg_ServicesList, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReg_ServicesListRepository.GetMany(where);
}
public tblReg_ServicesList GettblReg_ServicesListById(int id)
{
 return _tblReg_ServicesListRepository.GetById(id);
}
public void InserttblReg_ServicesList(tblReg_ServicesList objtblReg_ServicesList)
{
_tblReg_ServicesListRepository.Add(objtblReg_ServicesList);
_unitOfWork.Commit();
}
public void InsertBulktblReg_ServicesList(IEnumerable<tblReg_ServicesList> objtblReg_ServicesList)
{
foreach (var item in objtblReg_ServicesList)
{
 _tblReg_ServicesListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReg_ServicesList(tblReg_ServicesList objtblReg_ServicesList)
{
   _tblReg_ServicesListRepository.Update(objtblReg_ServicesList);
   _unitOfWork.Commit();
 }
public void DeletetblReg_ServicesList(tblReg_ServicesList objtblReg_ServicesList)
{
    _tblReg_ServicesListRepository.Delete(objtblReg_ServicesList);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReg_ServicesListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReg_ServicesListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReg_ServicesListRepository != null)
       {
           _tblReg_ServicesListRepository.Dispose();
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
 ~tblReg_ServicesListService()
 {
     Dispose();
 }
}
}
