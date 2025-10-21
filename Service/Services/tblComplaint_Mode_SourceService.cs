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
public class tblComplaint_Mode_SourceService : ItblComplaint_Mode_SourceService
{
private readonly ItblComplaint_Mode_SourceRepository _tblComplaint_Mode_SourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_Mode_SourceService(ItblComplaint_Mode_SourceRepository objtblComplaint_Mode_SourceRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_Mode_SourceRepository = objtblComplaint_Mode_SourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_Mode_SourceService Members
public IEnumerable<tblComplaint_Mode_Source> GettblComplaint_Mode_Sources()
{
 return _tblComplaint_Mode_SourceRepository.GetAll();
}
public IQueryable<tblComplaint_Mode_Source> GettblComplaint_Mode_Sources(Expression<Func<tblComplaint_Mode_Source, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_Mode_SourceRepository.GetMany(where);
}
public tblComplaint_Mode_Source GettblComplaint_Mode_SourceById(int id)
{
 return _tblComplaint_Mode_SourceRepository.GetById(id);
}
public void InserttblComplaint_Mode_Source(tblComplaint_Mode_Source objtblComplaint_Mode_Source)
{
_tblComplaint_Mode_SourceRepository.Add(objtblComplaint_Mode_Source);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_Mode_Source(IEnumerable<tblComplaint_Mode_Source> objtblComplaint_Mode_Source)
{
foreach (var item in objtblComplaint_Mode_Source)
{
 _tblComplaint_Mode_SourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_Mode_Source(tblComplaint_Mode_Source objtblComplaint_Mode_Source)
{
   _tblComplaint_Mode_SourceRepository.Update(objtblComplaint_Mode_Source);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_Mode_Source(tblComplaint_Mode_Source objtblComplaint_Mode_Source)
{
    _tblComplaint_Mode_SourceRepository.Delete(objtblComplaint_Mode_Source);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_Mode_SourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_Mode_SourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_Mode_SourceRepository != null)
       {
           _tblComplaint_Mode_SourceRepository.Dispose();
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
 ~tblComplaint_Mode_SourceService()
 {
     Dispose();
 }
}
}
