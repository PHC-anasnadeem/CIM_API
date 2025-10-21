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
public class tblNewsEvents_ImagesService : ItblNewsEvents_ImagesService
{
private readonly ItblNewsEvents_ImagesRepository _tblNewsEvents_ImagesRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsEvents_ImagesService(ItblNewsEvents_ImagesRepository objtblNewsEvents_ImagesRepository, IUnitofWork unitOfWork)
{
 _tblNewsEvents_ImagesRepository = objtblNewsEvents_ImagesRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsEvents_ImagesService Members
public IEnumerable<tblNewsEvents_Images> GettblNewsEvents_Imagess()
{
 return _tblNewsEvents_ImagesRepository.GetAll();
}
public IQueryable<tblNewsEvents_Images> GettblNewsEvents_Imagess(Expression<Func<tblNewsEvents_Images, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsEvents_ImagesRepository.GetMany(where);
}
public tblNewsEvents_Images GettblNewsEvents_ImagesById(int id)
{
 return _tblNewsEvents_ImagesRepository.GetById(id);
}
public void InserttblNewsEvents_Images(tblNewsEvents_Images objtblNewsEvents_Images)
{
_tblNewsEvents_ImagesRepository.Add(objtblNewsEvents_Images);
_unitOfWork.Commit();
}
public void InsertBulktblNewsEvents_Images(IEnumerable<tblNewsEvents_Images> objtblNewsEvents_Images)
{
foreach (var item in objtblNewsEvents_Images)
{
 _tblNewsEvents_ImagesRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsEvents_Images(tblNewsEvents_Images objtblNewsEvents_Images)
{
   _tblNewsEvents_ImagesRepository.Update(objtblNewsEvents_Images);
   _unitOfWork.Commit();
 }
public void DeletetblNewsEvents_Images(tblNewsEvents_Images objtblNewsEvents_Images)
{
    _tblNewsEvents_ImagesRepository.Delete(objtblNewsEvents_Images);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsEvents_ImagesRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsEvents_ImagesRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsEvents_ImagesRepository != null)
       {
           _tblNewsEvents_ImagesRepository.Dispose();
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
 ~tblNewsEvents_ImagesService()
 {
     Dispose();
 }
}
}
