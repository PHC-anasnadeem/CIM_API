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
public class tblAQCAGGREGATEDFACTS_LOGService : ItblAQCAGGREGATEDFACTS_LOGService
{
private readonly ItblAQCAGGREGATEDFACTS_LOGRepository _tblAQCAGGREGATEDFACTS_LOGRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCAGGREGATEDFACTS_LOGService(ItblAQCAGGREGATEDFACTS_LOGRepository objtblAQCAGGREGATEDFACTS_LOGRepository, IUnitofWork unitOfWork)
{
 _tblAQCAGGREGATEDFACTS_LOGRepository = objtblAQCAGGREGATEDFACTS_LOGRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCAGGREGATEDFACTS_LOGService Members
public IEnumerable<tblAQCAGGREGATEDFACTS_LOG> GettblAQCAGGREGATEDFACTS_LOGs()
{
 return _tblAQCAGGREGATEDFACTS_LOGRepository.GetAll();
}
public IQueryable<tblAQCAGGREGATEDFACTS_LOG> GettblAQCAGGREGATEDFACTS_LOGs(Expression<Func<tblAQCAGGREGATEDFACTS_LOG, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCAGGREGATEDFACTS_LOGRepository.GetMany(where);
}
public tblAQCAGGREGATEDFACTS_LOG GettblAQCAGGREGATEDFACTS_LOGById(int id)
{
 return _tblAQCAGGREGATEDFACTS_LOGRepository.GetById(id);
}
public void InserttblAQCAGGREGATEDFACTS_LOG(tblAQCAGGREGATEDFACTS_LOG objtblAQCAGGREGATEDFACTS_LOG)
{
_tblAQCAGGREGATEDFACTS_LOGRepository.Add(objtblAQCAGGREGATEDFACTS_LOG);
_unitOfWork.Commit();
}
public void InsertBulktblAQCAGGREGATEDFACTS_LOG(IEnumerable<tblAQCAGGREGATEDFACTS_LOG> objtblAQCAGGREGATEDFACTS_LOG)
{
foreach (var item in objtblAQCAGGREGATEDFACTS_LOG)
{
 _tblAQCAGGREGATEDFACTS_LOGRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCAGGREGATEDFACTS_LOG(tblAQCAGGREGATEDFACTS_LOG objtblAQCAGGREGATEDFACTS_LOG)
{
   _tblAQCAGGREGATEDFACTS_LOGRepository.Update(objtblAQCAGGREGATEDFACTS_LOG);
   _unitOfWork.Commit();
 }
public void DeletetblAQCAGGREGATEDFACTS_LOG(tblAQCAGGREGATEDFACTS_LOG objtblAQCAGGREGATEDFACTS_LOG)
{
    _tblAQCAGGREGATEDFACTS_LOGRepository.Delete(objtblAQCAGGREGATEDFACTS_LOG);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCAGGREGATEDFACTS_LOGRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCAGGREGATEDFACTS_LOGRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCAGGREGATEDFACTS_LOGRepository != null)
       {
           _tblAQCAGGREGATEDFACTS_LOGRepository.Dispose();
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
 ~tblAQCAGGREGATEDFACTS_LOGService()
 {
     Dispose();
 }
}
}
