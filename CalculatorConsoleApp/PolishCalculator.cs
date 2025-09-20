using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorConsoleApp;

internal static class PolishCalculator
{
    private enum OperandType : byte
    {
        AdditionOrSubtraction,
        MultiplicationOrDivision,
        OpeningParenthesis,
        ClosingParenthesis,
    }
    static Stack<char> tempStack = [];
    static string polishString = "";
    static double resultNumber = 0;
    static Queue<string> resultQueue = [];

    public static double CalculateString(string inputString)
    {
        if (string.IsNullOrEmpty(inputString))
            throw new ArgumentNullException(inputString);

        GeneratePolishStack(inputString);

        return resultNumber;
    }

    private static void GeneratePolishStack(string inputString)
    {
        var currentNumString = string.Empty;

        foreach (var currentChar in inputString)
            DealWIthCurrentChar(ref currentNumString, currentChar);
        ClearTempStack();

        while (resultQueue.Count > 0)
            Console.Write(resultQueue.Dequeue() + " ");
    }

    private static void DealWIthCurrentChar(ref string currentNumString, char currentChar)
    {
        if (IsDigitOrPoint(currentChar))
        {
            currentNumString += currentChar;
            return;
        }

        if (!string.IsNullOrEmpty(currentNumString))
        {
            resultQueue.Enqueue(currentNumString);
            currentNumString = string.Empty;
        }

        switch (GetOperandType(currentChar))
        {
            case OperandType.AdditionOrSubtraction:
                ClearTempStack();
                tempStack.Push(currentChar);
                return;

            case OperandType.MultiplicationOrDivision:
                ClearTempStack(OperandType.MultiplicationOrDivision);
                tempStack.Push(currentChar);
                return;

            case OperandType.OpeningParenthesis:
                tempStack.Push(currentChar);
                return;

            case OperandType.ClosingParenthesis:
                ClearTempStack();
                return;

            default:
                throw new InvalidOperationException();

        }
    }

    static bool IsDigitOrPoint(char c) => char.IsNumber(c) || c == '.' || c == ',';

    private static void ClearTempStack(OperandType operandTypeToClearTo =
                                       OperandType.OpeningParenthesis)
    {
        while (tempStack.Count > 0 &&
               IsTempStackLastOperandType(operandTypeToClearTo))
            MoveItemFromStackToQueue();
        if (IsTempStackLastOperandType(operandTypeToClearTo))
            tempStack.Pop();
    }
    private static void MoveItemFromStackToQueue()
        => resultQueue.Enqueue(Convert.ToString(tempStack.Pop()));
    private static bool IsTempStackLastOperandType(OperandType operandTypeToClearTo)
        => tempStack.Count != 0 && 
           GetOperandType(tempStack.Peek()) < operandTypeToClearTo;

    static OperandType GetOperandType(char operandChar) => operandChar switch
    {
        '-' or '+' => OperandType.AdditionOrSubtraction,
        '*' or '/' => OperandType.MultiplicationOrDivision,
        '(' => OperandType.OpeningParenthesis,
        ')' => OperandType.ClosingParenthesis,
        _ => throw new ArgumentException(polishString),
    };
}
