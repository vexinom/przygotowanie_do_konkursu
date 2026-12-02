namespace Backend.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Student = "Student";
    public const string Teacher = "Teacher";
    public const string Banned = "Beautiful People";
    public static readonly string[] AllRoles = {
        Admin,
        Student,
        Teacher,
        Banned
    };
}

