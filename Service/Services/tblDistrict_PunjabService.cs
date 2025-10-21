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
public class tblDistrict_PunjabService : ItblDistrict_PunjabService
{
private readonly ItblDistrict_PunjabRepository _tblDistrict_PunjabRepository;
private readonly IUnitofWork _unitOfWork;
public tblDistrict_PunjabService(ItblDistrict_PunjabRepository objtblDistrict_PunjabRepository, IUnitofWork unitOfWork)
{
 _tblDistrict_PunjabRepository = objtblDistrict_PunjabRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDistrict_PunjabService Members
public IEnumerable<tblDistrict_Punjab> GettblDistrict_Punjabs()
{
 return _tblDistrict_PunjabRepository.GetAll();
}
public IQueryable<tblDistrict_Punjab> GettblDistrict_Punjabs(Expression<Func<tblDistrict_Punjab, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDistrict_PunjabRepository.GetMany(where);
}
public tblDistrict_Punjab GettblDistrict_PunjabById(int id)
{
 return _tblDistrict_PunjabRepository.GetById(id);
}
public void InserttblDistrict_Punjab(tblDistrict_Punjab objtblDistrict_Punjab)
{
_tblDistrict_PunjabRepository.Add(objtblDistrict_Punjab);
_unitOfWork.Commit();
}
public void InsertBulktblDistrict_Punjab(IEnumerable<tblDistrict_Punjab> objtblDistrict_Punjab)
{
foreach (var item in objtblDistrict_Punjab)
{
 _tblDistrict_PunjabRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDistrict_Punjab(tblDistrict_Punjab objtblDistrict_Punjab)
{
   _tblDistrict_PunjabRepository.Update(objtblDistrict_Punjab);
   _unitOfWork.Commit();
 }
public void DeletetblDistrict_Punjab(tblDistrict_Punjab objtblDistrict_Punjab)
{
    _tblDistrict_PunjabRepository.Delete(objtblDistrict_Punjab);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDistrict_PunjabRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDistrict_PunjabRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDistrict_PunjabRepository != null)
       {
           _tblDistrict_PunjabRepository.Dispose();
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
 ~tblDistrict_PunjabService()
 {
     Dispose();
 }
}
}
