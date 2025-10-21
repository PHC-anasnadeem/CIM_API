using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItblBOCDecisionDocumentService : IDisposable
{
 IEnumerable<tblBOCDecisionDocument> GettblBOCDecisionDocuments();
IQueryable<tblBOCDecisionDocument> GettblBOCDecisionDocuments(Expression<Func<tblBOCDecisionDocument, bool>> where);
tblBOCDecisionDocument GettblBOCDecisionDocumentById(int id);
void InserttblBOCDecisionDocument(tblBOCDecisionDocument objtblBOCDecisionDocument);
void InsertBulktblBOCDecisionDocument(IEnumerable<tblBOCDecisionDocument> objtblBOCDecisionDocument);
void UpdatetblBOCDecisionDocument(tblBOCDecisionDocument objtblBOCDecisionDocument);
void DeletetblBOCDecisionDocument(tblBOCDecisionDocument objtblBOCDecisionDocument);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
