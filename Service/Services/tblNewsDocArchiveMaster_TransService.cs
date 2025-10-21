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
public class tblNewsDocArchiveMaster_TransService : ItblNewsDocArchiveMaster_TransService
{
private readonly ItblNewsDocArchiveMaster_TransRepository _tblNewsDocArchiveMaster_TransRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsDocArchiveMaster_TransService(ItblNewsDocArchiveMaster_TransRepository objtblNewsDocArchiveMaster_TransRepository, IUnitofWork unitOfWork)
{
 _tblNewsDocArchiveMaster_TransRepository = objtblNewsDocArchiveMaster_TransRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsDocArchiveMaster_TransService Members
public IEnumerable<tblNewsDocArchiveMaster_Trans> GettblNewsDocArchiveMaster_Transs()
{
 return _tblNewsDocArchiveMaster_TransRepository.GetAll();
}
public IQueryable<tblNewsDocArchiveMaster_Trans> GettblNewsDocArchiveMaster_Transs(Expression<Func<tblNewsDocArchiveMaster_Trans, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsDocArchiveMaster_TransRepository.GetMany(where);
}
public tblNewsDocArchiveMaster_Trans GettblNewsDocArchiveMaster_TransById(int id)
{
 return _tblNewsDocArchiveMaster_TransRepository.GetById(id);
}
public void InserttblNewsDocArchiveMaster_Trans(tblNewsDocArchiveMaster_Trans objtblNewsDocArchiveMaster_Trans)
{
_tblNewsDocArchiveMaster_TransRepository.Add(objtblNewsDocArchiveMaster_Trans);
_unitOfWork.Commit();
}
public void InsertBulktblNewsDocArchiveMaster_Trans(IEnumerable<tblNewsDocArchiveMaster_Trans> objtblNewsDocArchiveMaster_Trans)
{
foreach (var item in objtblNewsDocArchiveMaster_Trans)
{
 _tblNewsDocArchiveMaster_TransRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsDocArchiveMaster_Trans(tblNewsDocArchiveMaster_Trans objtblNewsDocArchiveMaster_Trans)
{
   _tblNewsDocArchiveMaster_TransRepository.Update(objtblNewsDocArchiveMaster_Trans);
   _unitOfWork.Commit();
 }
public void DeletetblNewsDocArchiveMaster_Trans(tblNewsDocArchiveMaster_Trans objtblNewsDocArchiveMaster_Trans)
{
    _tblNewsDocArchiveMaster_TransRepository.Delete(objtblNewsDocArchiveMaster_Trans);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsDocArchiveMaster_TransRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsDocArchiveMaster_TransRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsDocArchiveMaster_TransRepository != null)
       {
           _tblNewsDocArchiveMaster_TransRepository.Dispose();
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
 ~tblNewsDocArchiveMaster_TransService()
 {
     Dispose();
 }
}
}
