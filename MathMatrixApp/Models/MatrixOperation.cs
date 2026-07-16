namespace MathMatrixApp.Models;

public enum MatrixOperation
{
    Addition,              // جمع ماتریس
    Subtraction,           // تفریق ماتریس
    Multiplication,        // ضرب ماتریس
    ScalarMultiplication,  // ضرب در عدد
    Determinant,           // دترمینان
    Inverse,               // معکوس
    Transpose,             // ترانهاده
    Power,                 // توان ماتریس
    Eigenvalues,           // مقادیر ویژه
    Other                  // سایر عملیات
}