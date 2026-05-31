using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Entities;

/// <summary>
/// Kampüsteki öğretmen kullanıcısını temsil eder.
/// Akademik duyurular ve kampüs bildirimlerini alabilir.
/// </summary>
public class Teacher : User
{
  /// <inheritdoc />
  public override UserType UserType => UserType.Teacher;

  /// <summary>
  /// Yeni bir öğretmen kaydı oluşturur.
  /// </summary>
  /// <param name="id">Benzersiz kullanıcı kimliği.</param>
  /// <param name="firstName">Öğretmenin adı.</param>
  /// <param name="lastName">Öğretmenin soyadı.</param>
  public Teacher(string id, string firstName, string lastName)
  {
    Id = id;
    FirstName = firstName;
    LastName = lastName;
  }
}
