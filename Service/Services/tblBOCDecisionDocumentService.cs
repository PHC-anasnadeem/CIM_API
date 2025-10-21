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
public class tblBOCDecisionDocumentService : ItblBOCDecisionDocumentService
{
private readonly ItblBOCDecisionDocumentRepository _tblBOCDecisionDocumentRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionDocumentService(ItblBOCDecisionDocumentRepository objtblBOCDecisionDocumentRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionDocumentRepository = objtblBOCDecisionDocumentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionDocumentService Members
public IEnumerable<tblBOCDecisionDocument> GettblBOCDecisionDocuments()
{
 return _tblBOCDecisionDocumentRepository.GetAll();
}
public IQueryable<tblBOCDecisionDocument> GettblBOCDecisionDocuments(Expression<Func<tblBOCDecisionDocument, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionDocumentRepository.GetMany(where);
}
public tblBOCDecisionDocument GettblBOCDecisionDocumentById(int id)
{
 return _tblBOCDecisionDocumentRepository.GetById(id);
}
public void InserttblBOCDecisionDocument(tblBOCDecisionDocument objtblBOCDecisionDocument)
{
_tblBOCDecisionDocumentRepository.Add(objtblBOCDecisionDocument);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionDocument(IEnumerable<tblBOCDecisionDocument> objtblBOCDecisionDocument)
{
foreach (var item in objtblBOCDecisionDocument)
{
 _tblBOCDecisionDocumentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionDocument(tblBOCDecisionDocument objtblBOCDecisionDocument)
{
   _tblBOCDecisionDocumentRepository.Update(objtblBOCDecisionDocument);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionDocument(tblBOCDecisionDocument objtblBOCDecisionDocument)
{
    _tblBOCDecisionDocumentRepository.Delete(objtblBOCDecisionDocument);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionDocumentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionDocumentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionDocumentRepository != null)
       {
           _tblBOCDecisionDocumentRepository.Dispose();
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
 ~tblBOCDecisionDocumentService()
 {
     Dispose();
 }
}
}
