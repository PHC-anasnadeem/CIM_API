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
public class tblDistrict_OtherService : ItblDistrict_OtherService
{
private readonly ItblDistrict_OtherRepository _tblDistrict_OtherRepository;
private readonly IUnitofWork _unitOfWork;
public tblDistrict_OtherService(ItblDistrict_OtherRepository objtblDistrict_OtherRepository, IUnitofWork unitOfWork)
{
 _tblDistrict_OtherRepository = objtblDistrict_OtherRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDistrict_OtherService Members
public IEnumerable<tblDistrict_Other> GettblDistrict_Others()
{
 return _tblDistrict_OtherRepository.GetAll();
}
public IQueryable<tblDistrict_Other> GettblDistrict_Others(Expression<Func<tblDistrict_Other, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDistrict_OtherRepository.GetMany(where);
}
public tblDistrict_Other GettblDistrict_OtherById(int id)
{
 return _tblDistrict_OtherRepository.GetById(id);
}
public void InserttblDistrict_Other(tblDistrict_Other objtblDistrict_Other)
{
_tblDistrict_OtherRepository.Add(objtblDistrict_Other);
_unitOfWork.Commit();
}
public void InsertBulktblDistrict_Other(IEnumerable<tblDistrict_Other> objtblDistrict_Other)
{
foreach (var item in objtblDistrict_Other)
{
 _tblDistrict_OtherRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDistrict_Other(tblDistrict_Other objtblDistrict_Other)
{
   _tblDistrict_OtherRepository.Update(objtblDistrict_Other);
   _unitOfWork.Commit();
 }
public void DeletetblDistrict_Other(tblDistrict_Other objtblDistrict_Other)
{
    _tblDistrict_OtherRepository.Delete(objtblDistrict_Other);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDistrict_OtherRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDistrict_OtherRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDistrict_OtherRepository != null)
       {
           _tblDistrict_OtherRepository.Dispose();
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
 ~tblDistrict_OtherService()
 {
     Dispose();
 }
}
}
