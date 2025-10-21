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
public class tblHCSP_Council_TypeService : ItblHCSP_Council_TypeService
{
private readonly ItblHCSP_Council_TypeRepository _tblHCSP_Council_TypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_Council_TypeService(ItblHCSP_Council_TypeRepository objtblHCSP_Council_TypeRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_Council_TypeRepository = objtblHCSP_Council_TypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_Council_TypeService Members
public IEnumerable<tblHCSP_Council_Type> GettblHCSP_Council_Types()
{
 return _tblHCSP_Council_TypeRepository.GetAll();
}
public IQueryable<tblHCSP_Council_Type> GettblHCSP_Council_Types(Expression<Func<tblHCSP_Council_Type, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_Council_TypeRepository.GetMany(where);
}
public tblHCSP_Council_Type GettblHCSP_Council_TypeById(int id)
{
 return _tblHCSP_Council_TypeRepository.GetById(id);
}
public void InserttblHCSP_Council_Type(tblHCSP_Council_Type objtblHCSP_Council_Type)
{
_tblHCSP_Council_TypeRepository.Add(objtblHCSP_Council_Type);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_Council_Type(IEnumerable<tblHCSP_Council_Type> objtblHCSP_Council_Type)
{
foreach (var item in objtblHCSP_Council_Type)
{
 _tblHCSP_Council_TypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_Council_Type(tblHCSP_Council_Type objtblHCSP_Council_Type)
{
   _tblHCSP_Council_TypeRepository.Update(objtblHCSP_Council_Type);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_Council_Type(tblHCSP_Council_Type objtblHCSP_Council_Type)
{
    _tblHCSP_Council_TypeRepository.Delete(objtblHCSP_Council_Type);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_Council_TypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_Council_TypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_Council_TypeRepository != null)
       {
           _tblHCSP_Council_TypeRepository.Dispose();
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
 ~tblHCSP_Council_TypeService()
 {
     Dispose();
 }
}
}
