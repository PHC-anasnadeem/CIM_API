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
public class tblArtist_Detail_ImageService : ItblArtist_Detail_ImageService
{
private readonly ItblArtist_Detail_ImageRepository _tblArtist_Detail_ImageRepository;
private readonly IUnitofWork _unitOfWork;
public tblArtist_Detail_ImageService(ItblArtist_Detail_ImageRepository objtblArtist_Detail_ImageRepository, IUnitofWork unitOfWork)
{
 _tblArtist_Detail_ImageRepository = objtblArtist_Detail_ImageRepository;
 _unitOfWork = unitOfWork;
}
#region ItblArtist_Detail_ImageService Members
public IEnumerable<tblArtist_Detail_Image> GettblArtist_Detail_Images()
{
 return _tblArtist_Detail_ImageRepository.GetAll();
}
public IQueryable<tblArtist_Detail_Image> GettblArtist_Detail_Images(Expression<Func<tblArtist_Detail_Image, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblArtist_Detail_ImageRepository.GetMany(where);
}
public tblArtist_Detail_Image GettblArtist_Detail_ImageById(int id)
{
 return _tblArtist_Detail_ImageRepository.GetById(id);
}
public void InserttblArtist_Detail_Image(tblArtist_Detail_Image objtblArtist_Detail_Image)
{
_tblArtist_Detail_ImageRepository.Add(objtblArtist_Detail_Image);
_unitOfWork.Commit();
}
public void InsertBulktblArtist_Detail_Image(IEnumerable<tblArtist_Detail_Image> objtblArtist_Detail_Image)
{
foreach (var item in objtblArtist_Detail_Image)
{
 _tblArtist_Detail_ImageRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblArtist_Detail_Image(tblArtist_Detail_Image objtblArtist_Detail_Image)
{
   _tblArtist_Detail_ImageRepository.Update(objtblArtist_Detail_Image);
   _unitOfWork.Commit();
 }
public void DeletetblArtist_Detail_Image(tblArtist_Detail_Image objtblArtist_Detail_Image)
{
    _tblArtist_Detail_ImageRepository.Delete(objtblArtist_Detail_Image);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblArtist_Detail_ImageRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblArtist_Detail_ImageRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblArtist_Detail_ImageRepository != null)
       {
           _tblArtist_Detail_ImageRepository.Dispose();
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
 ~tblArtist_Detail_ImageService()
 {
     Dispose();
 }
}
}
