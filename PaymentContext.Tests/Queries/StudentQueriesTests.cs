using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.Queries;
using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Tests.Queries;

[TestClass]
public class StudentQueriesTests
{
    private readonly IList<Student> _students;

    public StudentQueriesTests()
    {
        _students = new List<Student>();

        for (int i = 0; i < 10; i++)
        {
            _students.Add(new Student(new Name($"Teste{i.ToString()}","Silva"),
                                      new Document($"1111111111{i}",EDocumentType.CPF),
                                      new Email($"teste{i.ToString()}@gmail.com"),
                                      new Address($"rua{i.ToString()}", i.ToString(),"Cidade Teste","MG","123456")));
        }     
    }

    [TestMethod]
    public void ReturnNullWhenDocumentNotExists()
    {
        var student = _students.AsQueryable().FirstOrDefault(StudentQueries.GetStudentByDocument("12345678900"));
        Assert.AreEqual(null, student);
    }

    [TestMethod]
    public void ReturnDocumentWhenDocumentNotExists()
    {
        var student = _students.AsQueryable().FirstOrDefault(StudentQueries.GetStudentByDocument("11111111116"));
        Assert.AreNotEqual(null, student);
        Assert.AreEqual("11111111116", student.Document.Number);
    }


}
