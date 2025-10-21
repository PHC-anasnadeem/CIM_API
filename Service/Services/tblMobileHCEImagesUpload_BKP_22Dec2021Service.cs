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
public class tblMobileHCEImagesUpload_BKP_22Dec2021Service : ItblMobileHCEImagesUpload_BKP_22Dec2021Service
{
private readonly ItblMobileHCEImagesUpload_BKP_22Dec2021Repository _tblMobileHCEImagesUpload_BKP_22Dec2021Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileHCEImagesUpload_BKP_22Dec2021Service(ItblMobileHCEImagesUpload_BKP_22Dec2021Repository objtblMobileHCEImagesUpload_BKP_22Dec2021Repository, IUnitofWork unitOfWork)
{
 _tblMobileHCEImagesUpload_BKP_22Dec2021Repository = objtblMobileHCEImagesUpload_BKP_22Dec2021Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileHCEImagesUpload_BKP_22Dec2021Service Members
public IEnumerable<tblMobileHCEImagesUpload_BKP_22Dec2021> GettblMobileHCEImagesUpload_BKP_22Dec2021s()
{
 return _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.GetAll();
}
public IQueryable<tblMobileHCEImagesUpload_BKP_22Dec2021> GettblMobileHCEImagesUpload_BKP_22Dec2021s(Expression<Func<tblMobileHCEImagesUpload_BKP_22Dec2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.GetMany(where);
}
public tblMobileHCEImagesUpload_BKP_22Dec2021 GettblMobileHCEImagesUpload_BKP_22Dec2021ById(int id)
{
 return _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.GetById(id);
}
public void InserttblMobileHCEImagesUpload_BKP_22Dec2021(tblMobileHCEImagesUpload_BKP_22Dec2021 objtblMobileHCEImagesUpload_BKP_22Dec2021)
{
_tblMobileHCEImagesUpload_BKP_22Dec2021Repository.Add(objtblMobileHCEImagesUpload_BKP_22Dec2021);
_unitOfWork.Commit();
}
public void InsertBulktblMobileHCEImagesUpload_BKP_22Dec2021(IEnumerable<tblMobileHCEImagesUpload_BKP_22Dec2021> objtblMobileHCEImagesUpload_BKP_22Dec2021)
{
foreach (var item in objtblMobileHCEImagesUpload_BKP_22Dec2021)
{
 _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileHCEImagesUpload_BKP_22Dec2021(tblMobileHCEImagesUpload_BKP_22Dec2021 objtblMobileHCEImagesUpload_BKP_22Dec2021)
{
   _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.Update(objtblMobileHCEImagesUpload_BKP_22Dec2021);
   _unitOfWork.Commit();
 }
public void DeletetblMobileHCEImagesUpload_BKP_22Dec2021(tblMobileHCEImagesUpload_BKP_22Dec2021 objtblMobileHCEImagesUpload_BKP_22Dec2021)
{
    _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.Delete(objtblMobileHCEImagesUpload_BKP_22Dec2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileHCEImagesUpload_BKP_22Dec2021Repository != null)
       {
           _tblMobileHCEImagesUpload_BKP_22Dec2021Repository.Dispose();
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
 ~tblMobileHCEImagesUpload_BKP_22Dec2021Service()
 {
     Dispose();
 }
}
}
