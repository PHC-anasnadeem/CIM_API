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
public class tblInstrument_TypeService : ItblInstrument_TypeService
{
private readonly ItblInstrument_TypeRepository _tblInstrument_TypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblInstrument_TypeService(ItblInstrument_TypeRepository objtblInstrument_TypeRepository, IUnitofWork unitOfWork)
{
 _tblInstrument_TypeRepository = objtblInstrument_TypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblInstrument_TypeService Members
public IEnumerable<tblInstrument_Type> GettblInstrument_Types()
{
 return _tblInstrument_TypeRepository.GetAll();
}
public IQueryable<tblInstrument_Type> GettblInstrument_Types(Expression<Func<tblInstrument_Type, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblInstrument_TypeRepository.GetMany(where);
}
public tblInstrument_Type GettblInstrument_TypeById(int id)
{
 return _tblInstrument_TypeRepository.GetById(id);
}
public void InserttblInstrument_Type(tblInstrument_Type objtblInstrument_Type)
{
_tblInstrument_TypeRepository.Add(objtblInstrument_Type);
_unitOfWork.Commit();
}
public void InsertBulktblInstrument_Type(IEnumerable<tblInstrument_Type> objtblInstrument_Type)
{
foreach (var item in objtblInstrument_Type)
{
 _tblInstrument_TypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblInstrument_Type(tblInstrument_Type objtblInstrument_Type)
{
   _tblInstrument_TypeRepository.Update(objtblInstrument_Type);
   _unitOfWork.Commit();
 }
public void DeletetblInstrument_Type(tblInstrument_Type objtblInstrument_Type)
{
    _tblInstrument_TypeRepository.Delete(objtblInstrument_Type);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblInstrument_TypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblInstrument_TypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblInstrument_TypeRepository != null)
       {
           _tblInstrument_TypeRepository.Dispose();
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
 ~tblInstrument_TypeService()
 {
     Dispose();
 }
}
}
