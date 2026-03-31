using System;

namespace lab6 {
  public class MatrixException : Exception {
    public MatrixException(string message) : base(message) { }
  }

  public class MatrixSizeMismatchException : MatrixException {
    public MatrixSizeMismatchException(string message) : base(message) { }
  }

  public class MatrixNotInvertibleException : MatrixException {
    public MatrixNotInvertibleException(string message) : base(message) { }
  }
}
