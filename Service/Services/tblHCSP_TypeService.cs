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
public class tblHCSP_TypeService : ItblHCSP_TypeService
{
private readonly ItblHCSP_TypeRepository _tblHCSP_TypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_TypeService(ItblHCSP_TypeRepository objtblHCSP_TypeRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_TypeRepository = objtblHCSP_TypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_TypeService Members
public IEnumerable<tblHCSP_Type> GettblHCSP_Types()
{
 return _tblHCSP_TypeRepository.GetAll();
}
public IQueryable<tblHCSP_Type> GettblHCSP_Types(Expression<Func<tblHCSP_Type, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_TypeRepository.GetMany(where);
}
public tblHCSP_Type GettblHCSP_TypeById(int id)
{
 return _tblHCSP_TypeRepository.GetById(id);
}
public void InserttblHCSP_Type(tblHCSP_Type objtblHCSP_Type)
{
_tblHCSP_TypeRepository.Add(objtblHCSP_Type);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_Type(IEnumerable<tblHCSP_Type> objtblHCSP_Type)
{
foreach (var item in objtblHCSP_Type)
{
 _tblHCSP_TypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_Type(tblHCSP_Type objtblHCSP_Type)
{
   _tblHCSP_TypeRepository.Update(objtblHCSP_Type);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_Type(tblHCSP_Type objtblHCSP_Type)
{
    _tblHCSP_TypeRepository.Delete(objtblHCSP_Type);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_TypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_TypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_TypeRepository != null)
       {
           _tblHCSP_TypeRepository.Dispose();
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
 ~tblHCSP_TypeService()
 {
     Dispose();
 }
}
}
