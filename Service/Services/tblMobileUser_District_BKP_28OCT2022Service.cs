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
public class tblMobileUser_District_BKP_28OCT2022Service : ItblMobileUser_District_BKP_28OCT2022Service
{
private readonly ItblMobileUser_District_BKP_28OCT2022Repository _tblMobileUser_District_BKP_28OCT2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUser_District_BKP_28OCT2022Service(ItblMobileUser_District_BKP_28OCT2022Repository objtblMobileUser_District_BKP_28OCT2022Repository, IUnitofWork unitOfWork)
{
 _tblMobileUser_District_BKP_28OCT2022Repository = objtblMobileUser_District_BKP_28OCT2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUser_District_BKP_28OCT2022Service Members
public IEnumerable<tblMobileUser_District_BKP_28OCT2022> GettblMobileUser_District_BKP_28OCT2022s()
{
 return _tblMobileUser_District_BKP_28OCT2022Repository.GetAll();
}
public IQueryable<tblMobileUser_District_BKP_28OCT2022> GettblMobileUser_District_BKP_28OCT2022s(Expression<Func<tblMobileUser_District_BKP_28OCT2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUser_District_BKP_28OCT2022Repository.GetMany(where);
}
public tblMobileUser_District_BKP_28OCT2022 GettblMobileUser_District_BKP_28OCT2022ById(int id)
{
 return _tblMobileUser_District_BKP_28OCT2022Repository.GetById(id);
}
public void InserttblMobileUser_District_BKP_28OCT2022(tblMobileUser_District_BKP_28OCT2022 objtblMobileUser_District_BKP_28OCT2022)
{
_tblMobileUser_District_BKP_28OCT2022Repository.Add(objtblMobileUser_District_BKP_28OCT2022);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUser_District_BKP_28OCT2022(IEnumerable<tblMobileUser_District_BKP_28OCT2022> objtblMobileUser_District_BKP_28OCT2022)
{
foreach (var item in objtblMobileUser_District_BKP_28OCT2022)
{
 _tblMobileUser_District_BKP_28OCT2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUser_District_BKP_28OCT2022(tblMobileUser_District_BKP_28OCT2022 objtblMobileUser_District_BKP_28OCT2022)
{
   _tblMobileUser_District_BKP_28OCT2022Repository.Update(objtblMobileUser_District_BKP_28OCT2022);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUser_District_BKP_28OCT2022(tblMobileUser_District_BKP_28OCT2022 objtblMobileUser_District_BKP_28OCT2022)
{
    _tblMobileUser_District_BKP_28OCT2022Repository.Delete(objtblMobileUser_District_BKP_28OCT2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUser_District_BKP_28OCT2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUser_District_BKP_28OCT2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUser_District_BKP_28OCT2022Repository != null)
       {
           _tblMobileUser_District_BKP_28OCT2022Repository.Dispose();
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
 ~tblMobileUser_District_BKP_28OCT2022Service()
 {
     Dispose();
 }
}
}
