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
public class tblReg_MachineryListService : ItblReg_MachineryListService
{
private readonly ItblReg_MachineryListRepository _tblReg_MachineryListRepository;
private readonly IUnitofWork _unitOfWork;
public tblReg_MachineryListService(ItblReg_MachineryListRepository objtblReg_MachineryListRepository, IUnitofWork unitOfWork)
{
 _tblReg_MachineryListRepository = objtblReg_MachineryListRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReg_MachineryListService Members
public IEnumerable<tblReg_MachineryList> GettblReg_MachineryLists()
{
 return _tblReg_MachineryListRepository.GetAll();
}
public IQueryable<tblReg_MachineryList> GettblReg_MachineryLists(Expression<Func<tblReg_MachineryList, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReg_MachineryListRepository.GetMany(where);
}
public tblReg_MachineryList GettblReg_MachineryListById(int id)
{
 return _tblReg_MachineryListRepository.GetById(id);
}
public void InserttblReg_MachineryList(tblReg_MachineryList objtblReg_MachineryList)
{
_tblReg_MachineryListRepository.Add(objtblReg_MachineryList);
_unitOfWork.Commit();
}
public void InsertBulktblReg_MachineryList(IEnumerable<tblReg_MachineryList> objtblReg_MachineryList)
{
foreach (var item in objtblReg_MachineryList)
{
 _tblReg_MachineryListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReg_MachineryList(tblReg_MachineryList objtblReg_MachineryList)
{
   _tblReg_MachineryListRepository.Update(objtblReg_MachineryList);
   _unitOfWork.Commit();
 }
public void DeletetblReg_MachineryList(tblReg_MachineryList objtblReg_MachineryList)
{
    _tblReg_MachineryListRepository.Delete(objtblReg_MachineryList);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReg_MachineryListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReg_MachineryListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReg_MachineryListRepository != null)
       {
           _tblReg_MachineryListRepository.Dispose();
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
 ~tblReg_MachineryListService()
 {
     Dispose();
 }
}
}
