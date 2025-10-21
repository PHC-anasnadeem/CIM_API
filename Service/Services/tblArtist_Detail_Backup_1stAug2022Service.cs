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
public class tblArtist_Detail_Backup_1stAug2022Service : ItblArtist_Detail_Backup_1stAug2022Service
{
private readonly ItblArtist_Detail_Backup_1stAug2022Repository _tblArtist_Detail_Backup_1stAug2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblArtist_Detail_Backup_1stAug2022Service(ItblArtist_Detail_Backup_1stAug2022Repository objtblArtist_Detail_Backup_1stAug2022Repository, IUnitofWork unitOfWork)
{
 _tblArtist_Detail_Backup_1stAug2022Repository = objtblArtist_Detail_Backup_1stAug2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblArtist_Detail_Backup_1stAug2022Service Members
public IEnumerable<tblArtist_Detail_Backup_1stAug2022> GettblArtist_Detail_Backup_1stAug2022s()
{
 return _tblArtist_Detail_Backup_1stAug2022Repository.GetAll();
}
public IQueryable<tblArtist_Detail_Backup_1stAug2022> GettblArtist_Detail_Backup_1stAug2022s(Expression<Func<tblArtist_Detail_Backup_1stAug2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblArtist_Detail_Backup_1stAug2022Repository.GetMany(where);
}
public tblArtist_Detail_Backup_1stAug2022 GettblArtist_Detail_Backup_1stAug2022ById(int id)
{
 return _tblArtist_Detail_Backup_1stAug2022Repository.GetById(id);
}
public void InserttblArtist_Detail_Backup_1stAug2022(tblArtist_Detail_Backup_1stAug2022 objtblArtist_Detail_Backup_1stAug2022)
{
_tblArtist_Detail_Backup_1stAug2022Repository.Add(objtblArtist_Detail_Backup_1stAug2022);
_unitOfWork.Commit();
}
public void InsertBulktblArtist_Detail_Backup_1stAug2022(IEnumerable<tblArtist_Detail_Backup_1stAug2022> objtblArtist_Detail_Backup_1stAug2022)
{
foreach (var item in objtblArtist_Detail_Backup_1stAug2022)
{
 _tblArtist_Detail_Backup_1stAug2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblArtist_Detail_Backup_1stAug2022(tblArtist_Detail_Backup_1stAug2022 objtblArtist_Detail_Backup_1stAug2022)
{
   _tblArtist_Detail_Backup_1stAug2022Repository.Update(objtblArtist_Detail_Backup_1stAug2022);
   _unitOfWork.Commit();
 }
public void DeletetblArtist_Detail_Backup_1stAug2022(tblArtist_Detail_Backup_1stAug2022 objtblArtist_Detail_Backup_1stAug2022)
{
    _tblArtist_Detail_Backup_1stAug2022Repository.Delete(objtblArtist_Detail_Backup_1stAug2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblArtist_Detail_Backup_1stAug2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblArtist_Detail_Backup_1stAug2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblArtist_Detail_Backup_1stAug2022Repository != null)
       {
           _tblArtist_Detail_Backup_1stAug2022Repository.Dispose();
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
 ~tblArtist_Detail_Backup_1stAug2022Service()
 {
     Dispose();
 }
}
}
