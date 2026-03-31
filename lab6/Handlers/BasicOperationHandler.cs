using System;

namespace lab6 {
  public class BasicOperationHandler : MatrixOperationHandler {

    public override void Handle(int choice, SquareMatrix matrixA, SquareMatrix matrixB) {

      if (choice == 1) {
        Console.WriteLine(matrixA + matrixB);
        Console.ReadKey();
        return;
      }

      if (choice == 2) {
        Console.WriteLine(matrixA * matrixB);
        Console.ReadKey();
        return;
      }

      if (_nextHandler != null) {
        _nextHandler.Handle(choice, matrixA, matrixB);
      }
    }
  }
}
