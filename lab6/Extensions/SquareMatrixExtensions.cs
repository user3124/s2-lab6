using System;

namespace lab6 {
  public static class SquareMatrixExtensions {
    public static SquareMatrix Transpose(this SquareMatrix matrix) {
      int dimension = matrix.Dimension;
      SquareMatrix resultMatrix = new SquareMatrix(dimension);

      for (int rowIndex = 0; rowIndex < dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < dimension; ++columnIndex) {
          resultMatrix[rowIndex, columnIndex] =
            matrix[columnIndex, rowIndex];
        }
      }

      return resultMatrix;
    }

    public static double CalculateTrace(this SquareMatrix matrix) {
      int dimension = matrix.Dimension;
      double trace = 0;

      for (int index = 0; index < dimension; ++index) {
        trace += matrix[index, index];
      }

      return trace;
    }
  }
}
