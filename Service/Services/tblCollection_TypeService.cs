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
public class tblCollection_TypeService : ItblCollection_TypeService
{
private readonly ItblCollection_TypeRepository _tblCollection_TypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblCollection_TypeService(ItblCollection_TypeRepository objtblCollection_TypeRepository, IUnitofWork unitOfWork)
{
 _tblCollection_TypeRepository = objtblCollection_TypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCollection_TypeService Members
public IEnumerable<tblCollection_Type> GettblCollection_Types()
{
 return _tblCollection_TypeRepository.GetAll();
}
public IQueryable<tblCollection_Type> GettblCollection_Types(Expression<Func<tblCollection_Type, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCollection_TypeRepository.GetMany(where);
}
public tblCollection_Type GettblCollection_TypeById(int id)
{
 return _tblCollection_TypeRepository.GetById(id);
}
public void InserttblCollection_Type(tblCollection_Type objtblCollection_Type)
{
_tblCollection_TypeRepository.Add(objtblCollection_Type);
_unitOfWork.Commit();
}
public void InsertBulktblCollection_Type(IEnumerable<tblCollection_Type> objtblCollection_Type)
{
foreach (var item in objtblCollection_Type)
{
 _tblCollection_TypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCollection_Type(tblCollection_Type objtblCollection_Type)
{
   _tblCollection_TypeRepository.Update(objtblCollection_Type);
   _unitOfWork.Commit();
 }
public void DeletetblCollection_Type(tblCollection_Type objtblCollection_Type)
{
    _tblCollection_TypeRepository.Delete(objtblCollection_Type);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCollection_TypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCollection_TypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCollection_TypeRepository != null)
       {
           _tblCollection_TypeRepository.Dispose();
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
 ~tblCollection_TypeService()
 {
     Dispose();
 }
}
}
