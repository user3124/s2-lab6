using System;

namespace lab6 {
  public class AdvancedOperationHandler : MatrixOperationHandler {

    public override void Handle(int choice, SquareMatrix matrixA, SquareMatrix matrixB) {

      if (choice == 3) {
        Console.WriteLine(matrixA.Transpose());
        Console.ReadKey();
        return;
      }

      if (choice == 4) {
        Console.WriteLine(matrixA.CalculateTrace());
        Console.ReadKey();
        return;
      }

      if (_nextHandler != null) {
        _nextHandler.Handle(choice, matrixA, matrixB);
      }
    }
  }
}
