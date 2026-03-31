using System;

namespace lab6 {
  public class SquareMatrix : ICloneable, IComparable<SquareMatrix> {
    private double[,] _matrixData;
    private int _dimension;

    public int Dimension {
      get { return _dimension; }
    }

    // Пустая матрица
    public SquareMatrix(int dimension) {
      _dimension = dimension;
      _matrixData = new double[_dimension, _dimension];
    }

    // Случайная матрица (0..100)
    public SquareMatrix(int dimension, bool randomize) {
      _dimension = dimension;
      _matrixData = new double[_dimension, _dimension];

      if (randomize) {
        Random randomGenerator = new Random();

        for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
          for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
            _matrixData[rowIndex, columnIndex] = randomGenerator.NextDouble() * 100;
          }
        }
      }
    }

    // Конструктор из массива
    public SquareMatrix(double[,] sourceMatrix) {
      _dimension = sourceMatrix.GetLength(0);
      _matrixData = new double[_dimension, _dimension];

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          _matrixData[rowIndex, columnIndex] = sourceMatrix[rowIndex, columnIndex];
        }
      }
    }

    // Индексатор
    public double this[int rowIndex, int columnIndex] {
      get { return _matrixData[rowIndex, columnIndex]; }
      set { _matrixData[rowIndex, columnIndex] = value; }
    }

    // Глубокое копирование
    // SquareMatrix copyMatrix = (SquareMatrix)matrixA.Clone();
    public object Clone() {
      double[,] copyData = new double[_dimension, _dimension];

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          copyData[rowIndex, columnIndex] = _matrixData[rowIndex, columnIndex];
        }
      }

      return new SquareMatrix(copyData);
    }

    // Поверхностное копирование (копирует значение значимых типов)
    public SquareMatrix ShallowCopy() {
      return (SquareMatrix)this.MemberwiseClone();
    }

    // ToString
    public override string ToString() {
      string result = "";

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          result += $"{_matrixData[rowIndex, columnIndex],6:F2} ";
        }
        result += "\n";
      }

      return result;
    }

    // Детерминант (рекурсивный)
    public double CalculateDeterminant() {
      if (_dimension == 1) return _matrixData[0, 0];

      if (_dimension == 2) {
        return _matrixData[0, 0] * _matrixData[1, 1] -
               _matrixData[0, 1] * _matrixData[1, 0];
      }

      double determinant = 0;

      for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
        determinant += _matrixData[0, columnIndex] * Cofactor(0, columnIndex);
      }

      return determinant;
    }

    private double Cofactor(int excludedRow, int excludedColumn) {
      int newDimension = _dimension - 1;
      double[,] minor = new double[newDimension, newDimension];

      int minorRow = 0;

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        if (rowIndex == excludedRow) continue;

        int minorColumn = 0;

        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          if (columnIndex == excludedColumn) continue;

          minor[minorRow, minorColumn] = _matrixData[rowIndex, columnIndex];
          ++minorColumn;
        }

        ++minorRow;
      }

      SquareMatrix minorMatrix = new SquareMatrix(minor);

      double sign = ((excludedRow + excludedColumn) % 2 == 0) ? 1 : -1;

      return sign * minorMatrix.CalculateDeterminant();
    }

    // Обратная матрица
    public SquareMatrix Inverse() {
      double determinant = CalculateDeterminant();

      if (determinant == 0) {
        throw new MatrixNotInvertibleException("Матрица необратима.");
      }

      SquareMatrix resultMatrix = new SquareMatrix(_dimension);

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          resultMatrix[columnIndex, rowIndex] = Cofactor(rowIndex, columnIndex) / determinant;
        }
      }

      return resultMatrix;
    }

    // CompareTo (по детерминанту)
    public int CompareTo(SquareMatrix other) {
      double det1 = CalculateDeterminant();
      double det2 = other.CalculateDeterminant();

      return det1.CompareTo(det2);
    }

    // Equals
    public override bool Equals(object obj) {
      SquareMatrix other = obj as SquareMatrix;
      if (other == null) return false;

      if (_dimension != other._dimension) return false;

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          if (_matrixData[rowIndex, columnIndex] != other._matrixData[rowIndex, columnIndex]) {
            return false;
          }
        }
      }

      return true;
    }

    // GetHashCode
    public override int GetHashCode() {
      int hash = 17;

      for (int rowIndex = 0; rowIndex < _dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < _dimension; ++columnIndex) {
          hash = hash * 23 + _matrixData[rowIndex, columnIndex].GetHashCode();
        }
      }

      return hash;
    }

    // Сложение
    public static SquareMatrix operator +(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      if (firstMatrix.Dimension != secondMatrix.Dimension) {
        throw new MatrixSizeMismatchException("Размеры матриц должны совпадать.");
      }

      int dimension = firstMatrix.Dimension;
      SquareMatrix resultMatrix = new SquareMatrix(dimension);

      for (int rowIndex = 0; rowIndex < dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < dimension; ++columnIndex) {
          resultMatrix[rowIndex, columnIndex] =
            firstMatrix[rowIndex, columnIndex] + secondMatrix[rowIndex, columnIndex];
        }
      }

      return resultMatrix;
    }

    // Умножение
    public static SquareMatrix operator *(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      if (firstMatrix.Dimension != secondMatrix.Dimension) {
        throw new MatrixSizeMismatchException("Размеры матриц должны совпадать.");
      }

      int dimension = firstMatrix.Dimension;
      SquareMatrix resultMatrix = new SquareMatrix(dimension);

      for (int rowIndex = 0; rowIndex < dimension; ++rowIndex) {
        for (int columnIndex = 0; columnIndex < dimension; ++columnIndex) {
          double sum = 0;

          for (int multiplyIndex = 0; multiplyIndex < dimension; ++multiplyIndex) {
            sum += firstMatrix[rowIndex, multiplyIndex] *
                   secondMatrix[multiplyIndex, columnIndex];
          }

          resultMatrix[rowIndex, columnIndex] = sum;
        }
      }

      return resultMatrix;
    }

    // ==
    public static bool operator ==(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      if (ReferenceEquals(firstMatrix, secondMatrix)) return true;
      if (ReferenceEquals(firstMatrix, null) || ReferenceEquals(secondMatrix, null)) return false;

      return firstMatrix.Equals(secondMatrix);
    }

    // !=
    public static bool operator !=(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      return !(firstMatrix == secondMatrix);
    }

    // >
    public static bool operator >(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      return firstMatrix.CompareTo(secondMatrix) > 0;
    }

    // <
    public static bool operator <(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      return firstMatrix.CompareTo(secondMatrix) < 0;
    }

    // >=
    public static bool operator >=(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      return firstMatrix.CompareTo(secondMatrix) >= 0;
    }

    // <=
    public static bool operator <=(SquareMatrix firstMatrix, SquareMatrix secondMatrix) {
      return firstMatrix.CompareTo(secondMatrix) <= 0;
    }

    // true
    public static bool operator true(SquareMatrix matrix) {
      return matrix.CalculateDeterminant() != 0;
    }

    // false
    public static bool operator false(SquareMatrix matrix) {
      return matrix.CalculateDeterminant() == 0;
    }

    // Явное приведение к double (для детерминанта)
    public static explicit operator double(SquareMatrix matrix) {
      return matrix.CalculateDeterminant();
    }
  }
}
