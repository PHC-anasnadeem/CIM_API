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
public class tblMobileHCEImagesUpload_BKP_26Oct2023Service : ItblMobileHCEImagesUpload_BKP_26Oct2023Service
{
private readonly ItblMobileHCEImagesUpload_BKP_26Oct2023Repository _tblMobileHCEImagesUpload_BKP_26Oct2023Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileHCEImagesUpload_BKP_26Oct2023Service(ItblMobileHCEImagesUpload_BKP_26Oct2023Repository objtblMobileHCEImagesUpload_BKP_26Oct2023Repository, IUnitofWork unitOfWork)
{
 _tblMobileHCEImagesUpload_BKP_26Oct2023Repository = objtblMobileHCEImagesUpload_BKP_26Oct2023Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileHCEImagesUpload_BKP_26Oct2023Service Members
public IEnumerable<tblMobileHCEImagesUpload_BKP_26Oct2023> GettblMobileHCEImagesUpload_BKP_26Oct2023s()
{
 return _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.GetAll();
}
public IQueryable<tblMobileHCEImagesUpload_BKP_26Oct2023> GettblMobileHCEImagesUpload_BKP_26Oct2023s(Expression<Func<tblMobileHCEImagesUpload_BKP_26Oct2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.GetMany(where);
}
public tblMobileHCEImagesUpload_BKP_26Oct2023 GettblMobileHCEImagesUpload_BKP_26Oct2023ById(int id)
{
 return _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.GetById(id);
}
public void InserttblMobileHCEImagesUpload_BKP_26Oct2023(tblMobileHCEImagesUpload_BKP_26Oct2023 objtblMobileHCEImagesUpload_BKP_26Oct2023)
{
_tblMobileHCEImagesUpload_BKP_26Oct2023Repository.Add(objtblMobileHCEImagesUpload_BKP_26Oct2023);
_unitOfWork.Commit();
}
public void InsertBulktblMobileHCEImagesUpload_BKP_26Oct2023(IEnumerable<tblMobileHCEImagesUpload_BKP_26Oct2023> objtblMobileHCEImagesUpload_BKP_26Oct2023)
{
foreach (var item in objtblMobileHCEImagesUpload_BKP_26Oct2023)
{
 _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileHCEImagesUpload_BKP_26Oct2023(tblMobileHCEImagesUpload_BKP_26Oct2023 objtblMobileHCEImagesUpload_BKP_26Oct2023)
{
   _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.Update(objtblMobileHCEImagesUpload_BKP_26Oct2023);
   _unitOfWork.Commit();
 }
public void DeletetblMobileHCEImagesUpload_BKP_26Oct2023(tblMobileHCEImagesUpload_BKP_26Oct2023 objtblMobileHCEImagesUpload_BKP_26Oct2023)
{
    _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.Delete(objtblMobileHCEImagesUpload_BKP_26Oct2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileHCEImagesUpload_BKP_26Oct2023Repository != null)
       {
           _tblMobileHCEImagesUpload_BKP_26Oct2023Repository.Dispose();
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
 ~tblMobileHCEImagesUpload_BKP_26Oct2023Service()
 {
     Dispose();
 }
}
}
