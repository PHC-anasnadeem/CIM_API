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
public class tblMobileTeam_BKP_18FEB2022Service : ItblMobileTeam_BKP_18FEB2022Service
{
private readonly ItblMobileTeam_BKP_18FEB2022Repository _tblMobileTeam_BKP_18FEB2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileTeam_BKP_18FEB2022Service(ItblMobileTeam_BKP_18FEB2022Repository objtblMobileTeam_BKP_18FEB2022Repository, IUnitofWork unitOfWork)
{
 _tblMobileTeam_BKP_18FEB2022Repository = objtblMobileTeam_BKP_18FEB2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileTeam_BKP_18FEB2022Service Members
public IEnumerable<tblMobileTeam_BKP_18FEB2022> GettblMobileTeam_BKP_18FEB2022s()
{
 return _tblMobileTeam_BKP_18FEB2022Repository.GetAll();
}
public IQueryable<tblMobileTeam_BKP_18FEB2022> GettblMobileTeam_BKP_18FEB2022s(Expression<Func<tblMobileTeam_BKP_18FEB2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileTeam_BKP_18FEB2022Repository.GetMany(where);
}
public tblMobileTeam_BKP_18FEB2022 GettblMobileTeam_BKP_18FEB2022ById(int id)
{
 return _tblMobileTeam_BKP_18FEB2022Repository.GetById(id);
}
public void InserttblMobileTeam_BKP_18FEB2022(tblMobileTeam_BKP_18FEB2022 objtblMobileTeam_BKP_18FEB2022)
{
_tblMobileTeam_BKP_18FEB2022Repository.Add(objtblMobileTeam_BKP_18FEB2022);
_unitOfWork.Commit();
}
public void InsertBulktblMobileTeam_BKP_18FEB2022(IEnumerable<tblMobileTeam_BKP_18FEB2022> objtblMobileTeam_BKP_18FEB2022)
{
foreach (var item in objtblMobileTeam_BKP_18FEB2022)
{
 _tblMobileTeam_BKP_18FEB2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileTeam_BKP_18FEB2022(tblMobileTeam_BKP_18FEB2022 objtblMobileTeam_BKP_18FEB2022)
{
   _tblMobileTeam_BKP_18FEB2022Repository.Update(objtblMobileTeam_BKP_18FEB2022);
   _unitOfWork.Commit();
 }
public void DeletetblMobileTeam_BKP_18FEB2022(tblMobileTeam_BKP_18FEB2022 objtblMobileTeam_BKP_18FEB2022)
{
    _tblMobileTeam_BKP_18FEB2022Repository.Delete(objtblMobileTeam_BKP_18FEB2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileTeam_BKP_18FEB2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileTeam_BKP_18FEB2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileTeam_BKP_18FEB2022Repository != null)
       {
           _tblMobileTeam_BKP_18FEB2022Repository.Dispose();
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
 ~tblMobileTeam_BKP_18FEB2022Service()
 {
     Dispose();
 }
}
}
