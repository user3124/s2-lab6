using System;

namespace lab6 {
  public abstract class MatrixOperationHandler {
    protected MatrixOperationHandler _nextHandler;

    public void SetNext(MatrixOperationHandler nextHandler) {
      _nextHandler = nextHandler;
    }

    public abstract void Handle(int choice, SquareMatrix matrixA, SquareMatrix matrixB);
  }
}
