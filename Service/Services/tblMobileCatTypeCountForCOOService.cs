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
public class tblMobileCatTypeCountForCOOService : ItblMobileCatTypeCountForCOOService
{
private readonly ItblMobileCatTypeCountForCOORepository _tblMobileCatTypeCountForCOORepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileCatTypeCountForCOOService(ItblMobileCatTypeCountForCOORepository objtblMobileCatTypeCountForCOORepository, IUnitofWork unitOfWork)
{
 _tblMobileCatTypeCountForCOORepository = objtblMobileCatTypeCountForCOORepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileCatTypeCountForCOOService Members
public IEnumerable<tblMobileCatTypeCountForCOO> GettblMobileCatTypeCountForCOOs()
{
 return _tblMobileCatTypeCountForCOORepository.GetAll();
}
public IQueryable<tblMobileCatTypeCountForCOO> GettblMobileCatTypeCountForCOOs(Expression<Func<tblMobileCatTypeCountForCOO, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileCatTypeCountForCOORepository.GetMany(where);
}
public tblMobileCatTypeCountForCOO GettblMobileCatTypeCountForCOOById(int id)
{
 return _tblMobileCatTypeCountForCOORepository.GetById(id);
}
public void InserttblMobileCatTypeCountForCOO(tblMobileCatTypeCountForCOO objtblMobileCatTypeCountForCOO)
{
_tblMobileCatTypeCountForCOORepository.Add(objtblMobileCatTypeCountForCOO);
_unitOfWork.Commit();
}
public void InsertBulktblMobileCatTypeCountForCOO(IEnumerable<tblMobileCatTypeCountForCOO> objtblMobileCatTypeCountForCOO)
{
foreach (var item in objtblMobileCatTypeCountForCOO)
{
 _tblMobileCatTypeCountForCOORepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileCatTypeCountForCOO(tblMobileCatTypeCountForCOO objtblMobileCatTypeCountForCOO)
{
   _tblMobileCatTypeCountForCOORepository.Update(objtblMobileCatTypeCountForCOO);
   _unitOfWork.Commit();
 }
public void DeletetblMobileCatTypeCountForCOO(tblMobileCatTypeCountForCOO objtblMobileCatTypeCountForCOO)
{
    _tblMobileCatTypeCountForCOORepository.Delete(objtblMobileCatTypeCountForCOO);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileCatTypeCountForCOORepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileCatTypeCountForCOORepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileCatTypeCountForCOORepository != null)
       {
           _tblMobileCatTypeCountForCOORepository.Dispose();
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
 ~tblMobileCatTypeCountForCOOService()
 {
     Dispose();
 }
}
}
