using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Entities;

/// <summary>
/// Kampüsteki öğrenci kullanıcısını temsil eder.
/// Sınav, etkinlik ve yemekhane gibi duyurulardan haberdar olabilir.
/// </summary>
public class Student : User
{
  /// <inheritdoc />
  public override UserType UserType => UserType.Student;

  /// <summary>
  /// Yeni bir öğrenci kaydı oluşturur.
  /// </summary>
  /// <param name="id">Benzersiz kullanıcı kimliği.</param>
  /// <param name="firstName">Öğrencinin adı.</param>
  /// <param name="lastName">Öğrencinin soyadı.</param>
  public Student(string id, string firstName, string lastName)
  {
    Id = id;
    FirstName = firstName;
    LastName = lastName;
  }
}
