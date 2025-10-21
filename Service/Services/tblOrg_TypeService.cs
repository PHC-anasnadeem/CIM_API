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
public class tblOrg_TypeService : ItblOrg_TypeService
{
private readonly ItblOrg_TypeRepository _tblOrg_TypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblOrg_TypeService(ItblOrg_TypeRepository objtblOrg_TypeRepository, IUnitofWork unitOfWork)
{
 _tblOrg_TypeRepository = objtblOrg_TypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblOrg_TypeService Members
public IEnumerable<tblOrg_Type> GettblOrg_Types()
{
 return _tblOrg_TypeRepository.GetAll();
}
public IQueryable<tblOrg_Type> GettblOrg_Types(Expression<Func<tblOrg_Type, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblOrg_TypeRepository.GetMany(where);
}
public tblOrg_Type GettblOrg_TypeById(int id)
{
 return _tblOrg_TypeRepository.GetById(id);
}
public void InserttblOrg_Type(tblOrg_Type objtblOrg_Type)
{
_tblOrg_TypeRepository.Add(objtblOrg_Type);
_unitOfWork.Commit();
}
public void InsertBulktblOrg_Type(IEnumerable<tblOrg_Type> objtblOrg_Type)
{
foreach (var item in objtblOrg_Type)
{
 _tblOrg_TypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblOrg_Type(tblOrg_Type objtblOrg_Type)
{
   _tblOrg_TypeRepository.Update(objtblOrg_Type);
   _unitOfWork.Commit();
 }
public void DeletetblOrg_Type(tblOrg_Type objtblOrg_Type)
{
    _tblOrg_TypeRepository.Delete(objtblOrg_Type);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblOrg_TypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblOrg_TypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblOrg_TypeRepository != null)
       {
           _tblOrg_TypeRepository.Dispose();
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
 ~tblOrg_TypeService()
 {
     Dispose();
 }
}
}
