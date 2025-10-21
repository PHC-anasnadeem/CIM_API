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
public class tblMobileHCEImagesUpload_BKP_17FEB2022Service : ItblMobileHCEImagesUpload_BKP_17FEB2022Service
{
private readonly ItblMobileHCEImagesUpload_BKP_17FEB2022Repository _tblMobileHCEImagesUpload_BKP_17FEB2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileHCEImagesUpload_BKP_17FEB2022Service(ItblMobileHCEImagesUpload_BKP_17FEB2022Repository objtblMobileHCEImagesUpload_BKP_17FEB2022Repository, IUnitofWork unitOfWork)
{
 _tblMobileHCEImagesUpload_BKP_17FEB2022Repository = objtblMobileHCEImagesUpload_BKP_17FEB2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileHCEImagesUpload_BKP_17FEB2022Service Members
public IEnumerable<tblMobileHCEImagesUpload_BKP_17FEB2022> GettblMobileHCEImagesUpload_BKP_17FEB2022s()
{
 return _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.GetAll();
}
public IQueryable<tblMobileHCEImagesUpload_BKP_17FEB2022> GettblMobileHCEImagesUpload_BKP_17FEB2022s(Expression<Func<tblMobileHCEImagesUpload_BKP_17FEB2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.GetMany(where);
}
public tblMobileHCEImagesUpload_BKP_17FEB2022 GettblMobileHCEImagesUpload_BKP_17FEB2022ById(int id)
{
 return _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.GetById(id);
}
public void InserttblMobileHCEImagesUpload_BKP_17FEB2022(tblMobileHCEImagesUpload_BKP_17FEB2022 objtblMobileHCEImagesUpload_BKP_17FEB2022)
{
_tblMobileHCEImagesUpload_BKP_17FEB2022Repository.Add(objtblMobileHCEImagesUpload_BKP_17FEB2022);
_unitOfWork.Commit();
}
public void InsertBulktblMobileHCEImagesUpload_BKP_17FEB2022(IEnumerable<tblMobileHCEImagesUpload_BKP_17FEB2022> objtblMobileHCEImagesUpload_BKP_17FEB2022)
{
foreach (var item in objtblMobileHCEImagesUpload_BKP_17FEB2022)
{
 _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileHCEImagesUpload_BKP_17FEB2022(tblMobileHCEImagesUpload_BKP_17FEB2022 objtblMobileHCEImagesUpload_BKP_17FEB2022)
{
   _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.Update(objtblMobileHCEImagesUpload_BKP_17FEB2022);
   _unitOfWork.Commit();
 }
public void DeletetblMobileHCEImagesUpload_BKP_17FEB2022(tblMobileHCEImagesUpload_BKP_17FEB2022 objtblMobileHCEImagesUpload_BKP_17FEB2022)
{
    _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.Delete(objtblMobileHCEImagesUpload_BKP_17FEB2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileHCEImagesUpload_BKP_17FEB2022Repository != null)
       {
           _tblMobileHCEImagesUpload_BKP_17FEB2022Repository.Dispose();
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
 ~tblMobileHCEImagesUpload_BKP_17FEB2022Service()
 {
     Dispose();
 }
}
}
