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
public class tblLegal_Payment_TypeService : ItblLegal_Payment_TypeService
{
private readonly ItblLegal_Payment_TypeRepository _tblLegal_Payment_TypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegal_Payment_TypeService(ItblLegal_Payment_TypeRepository objtblLegal_Payment_TypeRepository, IUnitofWork unitOfWork)
{
 _tblLegal_Payment_TypeRepository = objtblLegal_Payment_TypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegal_Payment_TypeService Members
public IEnumerable<tblLegal_Payment_Type> GettblLegal_Payment_Types()
{
 return _tblLegal_Payment_TypeRepository.GetAll();
}
public IQueryable<tblLegal_Payment_Type> GettblLegal_Payment_Types(Expression<Func<tblLegal_Payment_Type, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegal_Payment_TypeRepository.GetMany(where);
}
public tblLegal_Payment_Type GettblLegal_Payment_TypeById(int id)
{
 return _tblLegal_Payment_TypeRepository.GetById(id);
}
public void InserttblLegal_Payment_Type(tblLegal_Payment_Type objtblLegal_Payment_Type)
{
_tblLegal_Payment_TypeRepository.Add(objtblLegal_Payment_Type);
_unitOfWork.Commit();
}
public void InsertBulktblLegal_Payment_Type(IEnumerable<tblLegal_Payment_Type> objtblLegal_Payment_Type)
{
foreach (var item in objtblLegal_Payment_Type)
{
 _tblLegal_Payment_TypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegal_Payment_Type(tblLegal_Payment_Type objtblLegal_Payment_Type)
{
   _tblLegal_Payment_TypeRepository.Update(objtblLegal_Payment_Type);
   _unitOfWork.Commit();
 }
public void DeletetblLegal_Payment_Type(tblLegal_Payment_Type objtblLegal_Payment_Type)
{
    _tblLegal_Payment_TypeRepository.Delete(objtblLegal_Payment_Type);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegal_Payment_TypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegal_Payment_TypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegal_Payment_TypeRepository != null)
       {
           _tblLegal_Payment_TypeRepository.Dispose();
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
 ~tblLegal_Payment_TypeService()
 {
     Dispose();
 }
}
}
