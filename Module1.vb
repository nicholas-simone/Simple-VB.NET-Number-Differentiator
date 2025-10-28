Module Module1
    Dim firstNumber As Double
    Dim secondNumber As Double
    Dim numberAverage As Double


    Sub Main()
        Console.WriteLine("Greetings. I am a program meant to determine which of two numbers is larger, or if both are equal. I can also show you the average of both numbers!")
        firstNumber = CInt(InputBox$("Please enter the value for the first number"))
        secondNumber = CInt(InputBox$("Please enter the value for the second number"))

        Console.WriteLine("The first number is " & firstNumber)
        Console.WriteLine("The second number is " & secondNumber)

        If firstNumber = secondNumber Then
            Console.WriteLine("The first number and second number are equal.")
        Else
            If firstNumber > secondNumber Then
                Console.WriteLine("The first number is larger.")
            Else
                Console.WriteLine("The second number is larger.")
            End If
        End If

        numberAverage = (firstNumber + secondNumber) / 2
        Console.WriteLine("The average of both numbers is " & numberAverage)

        InputBox$("Your results are shown onscreen. Press enter to exit.")
    End Sub

End Module
