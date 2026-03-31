using System;

namespace lab6 {
  internal class Program {
    static void Main() {

      SquareMatrix matrixA = new SquareMatrix(3, true);
      SquareMatrix matrixB = new SquareMatrix(3, true);

      // Цепочка ответственности
      // Позволяет разделить логику операций, чтобы не делать огромный switch-case
      // (сложение/умножение в одном handler, transpose/trace/диагональ в другом) 
      BasicOperationHandler basicHandler = new BasicOperationHandler();
      AdvancedOperationHandler advancedHandler = new AdvancedOperationHandler();

      basicHandler.SetNext(advancedHandler);

      while (true) {
        Console.Clear();
        Console.WriteLine("  [ МЕНЮ ]");
        Console.WriteLine("[1] A + B");
        Console.WriteLine("[2] A * B");
        Console.WriteLine("[3] Транспонирование A");
        Console.WriteLine("[4] След матрицы A");
        Console.WriteLine("[5] Диагональный вид (делегат)");
        Console.WriteLine("[0] Выход");

        string input = Console.ReadLine();

        if (input == "0") break;

        int choice = int.Parse(input);

        if (choice == 5) {
          MatrixOperation makeDiagonal = delegate (SquareMatrix matrix) {
            SquareMatrix resultMatrix = (SquareMatrix)matrix.Clone();

            int dimension = resultMatrix.Dimension;

            for (int rowIndex = 0; rowIndex < dimension; ++rowIndex) {
              for (int columnIndex = 0; columnIndex < dimension; ++columnIndex) {
                if (rowIndex != columnIndex) {
                  resultMatrix[rowIndex, columnIndex] = 0;
                }
              }
            }

            return resultMatrix;
          };

          // makeDiagonal — переменная делегата, которая хранит анонимный метод
          Console.WriteLine(makeDiagonal(matrixA));
          Console.ReadKey();
          continue;
        }

        basicHandler.Handle(choice, matrixA, matrixB);
      }
    }
  }
}
